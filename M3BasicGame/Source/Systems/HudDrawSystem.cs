using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует над полем очки слева и оставшееся время справа.</summary>
public sealed class HudDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly HudSettings _settings;
    private readonly int _screenWidth;

    public HudDrawSystem(GameAssets assets, HudSettings settings, int screenWidth)
    {
        _assets = assets;
        _settings = settings;
        _screenWidth = screenWidth;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        foreach (var entity in world.Query<Score>())
            DrawText(spriteBatch, $"{_settings.ScoreLabel}{world.Get<Score>(entity).Points}", isRightAligned: false);

        foreach (var entity in world.Query<Countdown>())
        {
            // Округление вверх: 0 появляется только тогда, когда время действительно вышло.
            var seconds = (int)Math.Ceiling(world.Get<Countdown>(entity).Remaining);
            DrawText(spriteBatch, $"{_settings.TimeLabel}{seconds}", isRightAligned: true);
        }
    }

    private void DrawText(SpriteBatch spriteBatch, string text, bool isRightAligned)
    {
        var size = _assets.Font.MeasureString(text);
        var x = isRightAligned ? _screenWidth - _settings.Margin - size.X : _settings.Margin;
        var position = new Vector2(x, (_settings.Height - size.Y) / 2);
        spriteBatch.DrawString(_assets.Font, text, Vector2.Round(position), _settings.TextColor);
    }
}
