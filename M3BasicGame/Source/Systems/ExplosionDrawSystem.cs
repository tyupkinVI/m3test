using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует подготовку взрыва (бомба светлеет, к ней стягиваются искры) и сам взрыв: вспышку, шар, волну, искры.</summary>
public sealed class ExplosionDrawSystem : IDrawSystem
{
    /// <summary>Торможение искр: чем больше, тем быстрее они останавливаются.</summary>
    private const float SparkDrag = 5.5f;

    /// <summary>Падение искр, клеток в секунду за секунду.</summary>
    private const float SparkGravity = 3.6f;

    /// <summary>За какое время пройден путь, который виден как след искры.</summary>
    private const float SparkTrail = 0.035f;

    // Ниже размеры в клетках, а время и расстояние в долях от 0 до 1.

    /// <summary>Белое свечение на бомбе перед взрывом.</summary>
    private const float BombGlowSize = 0.95f;
    private const float BombGlowOpacity = 0.8f;

    // Искры, которые стягиваются к бомбе.
    private const float ChargeSparkMaxDelay = 0.35f;
    private const float ChargeSparkSpread = 0.4f;
    private const float ChargeSparkSize = 0.2f;
    private const float ChargeSparkFadeInSpeed = 3;
    private static readonly ValueSpan ChargeSparkDistance = new(1.15f, 1.55f);
    private static readonly ValueSpan ChargeCoreSize = new(0.25f, 0.7f);

    // Вспышка и шар с яркой серединой.
    private const float BallOpacity = 0.9f;
    private const float BallFading = 1.4f;
    private static readonly ValueSpan BallSize = new(0.8f, 4);
    private static readonly ValueSpan BallCoreSize = new(0.7f, 2.7f);
    private static readonly ValueSpan FlashSize = new(1.6f, 3.4f);

    // Ударная волна.
    private const float WaveFading = 1.3f;
    private static readonly ValueSpan WaveSize = new(0.6f, 4.1f);

    // Разлетающиеся искры.
    private const int SparkColorStep = 3;
    private const float SparkSpread = 0.5f;
    private const float SparkThinning = 0.7f;
    private const float SparkGlowSize = 0.3f;
    private const float SparkGlowShrinking = 0.5f;
    private const float SparkGlowOpacity = 0.5f;
    private static readonly ValueSpan SparkDurationPart = new(0.45f, 1);
    private static readonly ValueSpan SparkSpeedPart = new(0.4f, 1);
    private static readonly ValueSpan SparkWidth = new(0.04f, 0.075f);

    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly ExplosionEffectSettings _settings;

    /// <summary>Во сколько раз область взрыва больше, чем 3x3, для которой подобраны размеры.</summary>
    private readonly float _areaScale;

    public ExplosionDrawSystem(GameAssets assets, BoardLayout layout, BoardSettings board, BombBonusSettings bomb)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _settings = bomb.Effect;
        _areaScale = (1 + 2 * bomb.ExplosionRadius) / 3f;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var entity in world.Query<BombBonus, Vanishing>())
        {
            _layout.DrawInCell(spriteBatch, _assets.Glow, world.Get<Transform>(entity), BombGlowSize,
                GlowColor.Create(Color.White, BombGlowOpacity * world.Get<Vanishing>(entity).Progress));
        }

        foreach (var entity in world.Query<Explosion>())
            DrawCharge(spriteBatch, world.Get<Explosion>(entity), entity.Id);

        foreach (var entity in world.Query<Blast>())
        {
            var blast = world.Get<Blast>(entity);
            var elapsed = world.Get<Lifetime>(entity).Elapsed;
            DrawBall(spriteBatch, blast, elapsed);
            DrawWave(spriteBatch, blast, elapsed);
            DrawSparks(spriteBatch, blast, elapsed, entity.Id);
        }

        BoardClipping.End(spriteBatch);
    }

    private void DrawCharge(SpriteBatch spriteBatch, Explosion explosion, int seed)
    {
        var center = explosion.Center.ToVector2();
        var color = _board.Pieces[explosion.Kind].Color;
        var progress = Math.Min(explosion.Elapsed / explosion.Delay, 1);

        for (var i = 0; i < _settings.ChargeSparkCount; i++)
        {
            // Искры появляются не одновременно, но долетают до бомбы все вместе.
            var start = ChargeSparkMaxDelay * StableRandom.Get(seed, i, 0);
            var flight = (progress - start) / (1 - start);
            if (flight <= 0)
                continue;

            var direction = GetDirection(i, _settings.ChargeSparkCount, ChargeSparkSpread * StableRandom.Get(seed, i, 1));
            var distance = ChargeSparkDistance.At(StableRandom.Get(seed, i, 2)) * (1 - flight * flight);
            DrawGlow(spriteBatch, center + direction * distance, ChargeSparkSize, color, flight * ChargeSparkFadeInSpeed);
        }

        DrawGlow(spriteBatch, center, ChargeCoreSize.At(progress * progress), Color.White, progress * progress);
    }

    private void DrawBall(SpriteBatch spriteBatch, Blast blast, float elapsed)
    {
        var center = blast.Center.ToVector2();

        var progress = elapsed / _settings.BallDuration;
        if (progress < 1)
        {
            var size = Curves.EaseOut(progress);
            DrawGlow(spriteBatch, center, BallSize.At(size) * _areaScale,
                _board.Pieces[blast.Kind].Color, BallOpacity * MathF.Pow(1 - progress, BallFading));
            DrawGlow(spriteBatch, center, BallCoreSize.At(size) * _areaScale,
                _settings.CoreColor, (1 - progress) * (1 - progress));
        }

        var flash = elapsed / _settings.FlashDuration;
        if (flash < 1)
            DrawGlow(spriteBatch, center, FlashSize.At(flash) * _areaScale, Color.White, 1 - flash);
    }

    private void DrawWave(SpriteBatch spriteBatch, Blast blast, float elapsed)
    {
        var progress = elapsed / _settings.WaveDuration;
        if (progress >= 1)
            return;

        var transform = new Transform(blast.Center.ToVector2());
        var size = WaveSize.At(Curves.EaseOut(progress)) * _areaScale;
        var opacity = _settings.WaveOpacity * MathF.Pow(1 - progress, WaveFading);

        _layout.DrawInCell(spriteBatch, _assets.Wave, transform, size,
            GlowColor.Create(_board.Pieces[blast.Kind].Color, opacity));
        _layout.DrawInCell(spriteBatch, _assets.WaveCrest, transform, size, GlowColor.Create(Color.White, opacity));
    }

    private void DrawSparks(SpriteBatch spriteBatch, Blast blast, float elapsed, int seed)
    {
        for (var i = 0; i < _settings.SparkCount; i++)
        {
            var progress = elapsed / (_settings.SparkDuration * SparkDurationPart.At(StableRandom.Get(seed, i, 0)));
            if (progress >= 1)
                continue;

            var direction = GetDirection(i, _settings.SparkCount, SparkSpread * StableRandom.Get(seed, i, 1));
            var velocity = direction * _settings.SparkSpeed * SparkSpeedPart.At(StableRandom.Get(seed, i, 2)) * _areaScale;
            var head = blast.Center.ToVector2() + GetSparkPath(velocity, elapsed);
            var tail = blast.Center.ToVector2() + GetSparkPath(velocity, Math.Max(elapsed - SparkTrail, 0));

            var kindColor = _board.Pieces[blast.Kind].Color;
            var width = SparkWidth.At(StableRandom.Get(seed, i, 3)) * (1 - SparkThinning * progress);
            DrawSpark(spriteBatch, tail, head, width,
                GlowColor.Create(i % SparkColorStep == 0 ? _settings.SparkColor : kindColor, 1 - progress * progress));
            DrawGlow(spriteBatch, head, SparkGlowSize * (1 - SparkGlowShrinking * progress), kindColor,
                SparkGlowOpacity * (1 - progress));
        }
    }

    private void DrawSpark(SpriteBatch spriteBatch, Vector2 tail, Vector2 head, float width, Color color)
    {
        var texture = _assets.Spark;
        var path = head - tail;
        var scale = new Vector2(path.Length() + width, width) * _layout.CellSize / texture.Width;

        spriteBatch.Draw(texture, _layout.ToScreen((head + tail) / 2), null, color, MathF.Atan2(path.Y, path.X),
            texture.Bounds.Size.ToVector2() / 2, scale, SpriteEffects.None, 0);
    }

    private void DrawGlow(SpriteBatch spriteBatch, Vector2 position, float size, Color color, float opacity) =>
        _layout.DrawInCell(spriteBatch, _assets.Glow, new Transform(position), size, GlowColor.Create(color, opacity));

    /// <summary>Путь искры от центра: торможение о воздух и падение.</summary>
    private static Vector2 GetSparkPath(Vector2 velocity, float time) =>
        velocity * (1 - MathF.Exp(-SparkDrag * time)) / SparkDrag
        + new Vector2(0, SparkGravity * time * time / 2);

    /// <summary>Направление одной из искр: они разлетаются по кругу, но не идеально ровно.</summary>
    private static Vector2 GetDirection(int index, int count, float shift)
    {
        var angle = MathHelper.TwoPi * index / count + shift;
        return new Vector2(MathF.Cos(angle), MathF.Sin(angle));
    }
}
