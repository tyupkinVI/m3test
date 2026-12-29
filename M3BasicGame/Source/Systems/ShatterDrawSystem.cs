using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует уничтожение элемента: белую вспышку, а затем разлетающиеся куски его картинки.</summary>
public sealed class ShatterDrawSystem : IDrawSystem
{
    /// <summary>Насколько элемент увеличивается во время вспышки.</summary>
    private const float Swell = 0.1f;

    private const float FlashOpacity = 0.75f;

    /// <summary>За сколько секунд осколки остывают от белого до своего цвета.</summary>
    private const float CoolingDuration = 0.12f;

    private const float GlowDuration = 0.22f;

    /// <summary>Торможение осколков: чем больше, тем быстрее они останавливаются.</summary>
    private const float Drag = 3.5f;

    /// <summary>Начальная скорость вверх относительно наибольшей скорости разлёта.</summary>
    private const float Lift = 0.14f;

    private static readonly ValueSpan GlowSize = new(0.9f, 1.6f);

    /// <summary>Разброс направления осколков в радианах.</summary>
    private const float PartSpread = 0.9f;

    /// <summary>Насколько осколок уменьшается к концу полёта.</summary>
    private const float PartShrinking = 0.75f;

    /// <summary>Скорость среднего осколка относительно остальных.</summary>
    private const float CentralPartSpeed = 0.3f;

    // Доля от наибольшего времени жизни и наибольшей скорости из настроек.
    private static readonly ValueSpan PartDurationPart = new(0.6f, 1);
    private static readonly ValueSpan PartSpeedPart = new(0.5f, 1);

    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly ShatterAnimationSettings _settings;

    public ShatterDrawSystem(
        GameAssets assets, BoardLayout layout, BoardSettings board, ShatterAnimationSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var entity in world.Query<Shatter>())
        {
            var shatter = world.Get<Shatter>(entity);
            var elapsed = world.Get<Lifetime>(entity).Elapsed;
            var time = elapsed - _settings.FlashDuration;

            if (time < 0)
            {
                DrawFlash(spriteBatch, shatter, elapsed);
                continue;
            }

            DrawGlow(spriteBatch, shatter, time);
            for (var row = 0; row < _settings.PartsPerSide; row++)
            for (var column = 0; column < _settings.PartsPerSide; column++)
                DrawPart(spriteBatch, shatter, new Point(column, row), time, entity.Id);
        }

        BoardClipping.End(spriteBatch);
    }

    private void DrawFlash(SpriteBatch spriteBatch, Shatter shatter, float elapsed)
    {
        var progress = elapsed / _settings.FlashDuration;
        var transform = new Transform(shatter.Cell.ToVector2(), 1 + Swell * progress);

        _layout.DrawInCell(spriteBatch, _assets.Pieces[shatter.Kind], transform, _board.PieceScale);
        _layout.DrawInCell(spriteBatch, _assets.PieceSilhouettes[shatter.Kind], transform, _board.PieceScale,
            Color.White * (FlashOpacity * progress));
    }

    private void DrawGlow(SpriteBatch spriteBatch, Shatter shatter, float time)
    {
        var progress = time / GlowDuration;
        if (progress >= 1)
            return;

        var fading = 1 - progress;
        _layout.DrawInCell(spriteBatch, _assets.Glow, new Transform(shatter.Cell.ToVector2()),
            GlowSize.At(Curves.EaseOut(progress)),
            GlowColor.Create(_board.Pieces[shatter.Kind].Color, _settings.GlowOpacity * fading * fading));
    }

    private void DrawPart(SpriteBatch spriteBatch, Shatter shatter, Point part, float time, int seed)
    {
        var count = _settings.PartsPerSide;
        var index = part.Y * count + part.X;

        var progress = time / (_settings.PartDuration * PartDurationPart.At(StableRandom.Get(seed, index, 0)));
        if (progress >= 1)
            return;

        // Размер осколка и его место в целой картинке, в клетках.
        var size = _board.PieceScale * (1 + Swell) / count;
        var start = (part.ToVector2() - new Vector2((count - 1) / 2f)) * size;

        var velocity = GetVelocity(start, seed, index);
        var offset = start
                     + velocity * (1 - MathF.Exp(-Drag * time)) / Drag
                     + new Vector2(0, _settings.PartGravity * time * time / 2 - Lift * _settings.PartSpeed * time);

        var position = _layout.ToScreen(shatter.Cell.ToVector2() + offset);
        var rotation = _settings.PartSpin * (2 * StableRandom.Get(seed, index, 1) - 1) * time;
        var scale = size * (1 - PartShrinking * progress * progress) * _layout.CellSize;
        var opacity = 1 - progress * progress * progress;

        Draw(_assets.Pieces[shatter.Kind], opacity);

        var heat = 1 - time / CoolingDuration;
        if (heat > 0)
            Draw(_assets.PieceSilhouettes[shatter.Kind], FlashOpacity * heat);

        void Draw(Texture2D texture, float partOpacity)
        {
            // Границы кусков считаются от краёв картинки, чтобы не терять пиксели при делении с остатком.
            var from = new Point(texture.Width * part.X / count, texture.Height * part.Y / count);
            var to = new Point(texture.Width * (part.X + 1) / count, texture.Height * (part.Y + 1) / count);
            var source = new Rectangle(from, to - from);

            spriteBatch.Draw(texture, position, source, Color.White * partOpacity, rotation,
                source.Size.ToVector2() / 2, scale / source.Width, SpriteEffects.None, 0);
        }
    }

    /// <summary>Осколок летит от центра элемента с небольшим случайным отклонением, средний — почти на месте.</summary>
    private Vector2 GetVelocity(Vector2 start, int seed, int index)
    {
        var angle = MathF.Atan2(start.Y, start.X) + PartSpread * (StableRandom.Get(seed, index, 2) - 0.5f);
        var speed = _settings.PartSpeed * PartSpeedPart.At(StableRandom.Get(seed, index, 3));
        if (start == Vector2.Zero)
            speed *= CentralPartSpeed;

        return new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed;
    }
}
