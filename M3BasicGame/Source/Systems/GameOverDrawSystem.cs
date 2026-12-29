using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Затемняет поле и рисует панель с сообщением об окончании игры.</summary>
public sealed class GameOverDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly GameOverSettings _settings;

    public GameOverDrawSystem(GameAssets assets, BoardLayout layout, GameOverSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        foreach (var entity in world.Query<GameOverMessage>())
        {
            var panel = world.Get<GameOverMessage>(entity).Bounds;
            spriteBatch.Draw(_assets.Pixel, _layout.Bounds, Color.Black * _settings.BoardShade);
            spriteBatch.Draw(_assets.Pixel, panel, _settings.PanelColor);

            var textCenter = new Vector2(panel.Center.X, panel.Y + panel.Height / 4f);
            var textPosition = textCenter - _assets.Font.MeasureString(_settings.Text) / 2;
            spriteBatch.DrawString(_assets.Font, _settings.Text, Vector2.Round(textPosition), _settings.TextColor);
        }
    }
}
