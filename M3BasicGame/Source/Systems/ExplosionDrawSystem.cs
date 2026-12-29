using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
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
            var vanishing = world.Get<Vanishing>(entity);
            _layout.DrawInCell(spriteBatch, _assets.Glow, world.Get<Transform>(entity), 0.95f,
                GlowColor.Create(Color.White, 0.8f * vanishing.Elapsed / vanishing.Duration));
        }

        foreach (var entity in world.Query<Explosion>())
            DrawCharge(spriteBatch, world.Get<Explosion>(entity), entity.Id);

        foreach (var entity in world.Query<Blast>())
        {
            var blast = world.Get<Blast>(entity);
            DrawBall(spriteBatch, blast);
            DrawWave(spriteBatch, blast);
            DrawSparks(spriteBatch, blast, entity.Id);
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
            var start = 0.35f * StableRandom.Get(seed, i, 0);
            var flight = (progress - start) / (1 - start);
            if (flight <= 0)
                continue;

            var direction = GetDirection(i, _settings.ChargeSparkCount, 0.4f * StableRandom.Get(seed, i, 1));
            var distance = (1.15f + 0.4f * StableRandom.Get(seed, i, 2)) * (1 - flight * flight);
            DrawGlow(spriteBatch, center + direction * distance, 0.2f, color, flight * 3);
        }

        DrawGlow(spriteBatch, center, 0.25f + 0.45f * progress * progress, Color.White, progress * progress);
    }

    private void DrawBall(SpriteBatch spriteBatch, Blast blast)
    {
        var center = blast.Center.ToVector2();

        var progress = blast.Elapsed / _settings.BallDuration;
        if (progress < 1)
        {
            var size = EaseOut(progress);
            DrawGlow(spriteBatch, center, (0.8f + 3.2f * size) * _areaScale,
                _board.Pieces[blast.Kind].Color, 0.9f * MathF.Pow(1 - progress, 1.4f));
            DrawGlow(spriteBatch, center, (0.7f + 2 * size) * _areaScale,
                _settings.CoreColor, (1 - progress) * (1 - progress));
        }

        var flash = blast.Elapsed / _settings.FlashDuration;
        if (flash < 1)
            DrawGlow(spriteBatch, center, (1.6f + 1.8f * flash) * _areaScale, Color.White, 1 - flash);
    }

    private void DrawWave(SpriteBatch spriteBatch, Blast blast)
    {
        var progress = blast.Elapsed / _settings.WaveDuration;
        if (progress >= 1)
            return;

        var transform = new Transform(blast.Center.ToVector2());
        var size = (0.6f + 3.5f * EaseOut(progress)) * _areaScale;
        var opacity = _settings.WaveOpacity * MathF.Pow(1 - progress, 1.3f);

        _layout.DrawInCell(spriteBatch, _assets.Wave, transform, size,
            GlowColor.Create(_board.Pieces[blast.Kind].Color, opacity));
        _layout.DrawInCell(spriteBatch, _assets.WaveCrest, transform, size, GlowColor.Create(Color.White, opacity));
    }

    private void DrawSparks(SpriteBatch spriteBatch, Blast blast, int seed)
    {
        for (var i = 0; i < _settings.SparkCount; i++)
        {
            var progress = blast.Elapsed / (_settings.SparkDuration * (0.45f + 0.55f * StableRandom.Get(seed, i, 0)));
            if (progress >= 1)
                continue;

            var direction = GetDirection(i, _settings.SparkCount, 0.5f * StableRandom.Get(seed, i, 1));
            var velocity = direction * _settings.SparkSpeed * (0.4f + 0.6f * StableRandom.Get(seed, i, 2)) * _areaScale;
            var head = blast.Center.ToVector2() + GetSparkPath(velocity, blast.Elapsed);
            var tail = blast.Center.ToVector2() + GetSparkPath(velocity, Math.Max(blast.Elapsed - SparkTrail, 0));

            var kindColor = _board.Pieces[blast.Kind].Color;
            var width = (0.04f + 0.035f * StableRandom.Get(seed, i, 3)) * (1 - 0.7f * progress);
            DrawSpark(spriteBatch, tail, head, width,
                GlowColor.Create(i % 3 == 0 ? _settings.SparkColor : kindColor, 1 - progress * progress));
            DrawGlow(spriteBatch, head, 0.3f * (1 - 0.5f * progress), kindColor, 0.5f * (1 - progress));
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

    private static float EaseOut(float progress) => 1 - MathF.Pow(1 - progress, 3);
}
