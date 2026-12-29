using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

public sealed class ButtonDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly ButtonSettings _settings;

    public ButtonDrawSystem(GameAssets assets, ButtonSettings settings)
    {
        _assets = assets;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        foreach (var entity in world.Query<Button>())
        {
            var button = world.Get<Button>(entity);
            spriteBatch.Draw(_assets.Pixel, button.Bounds, button.IsHovered ? _settings.HoveredColor : _settings.Color);

            var textPosition = button.Bounds.Center.ToVector2() - _assets.Font.MeasureString(button.Text) / 2;
            spriteBatch.DrawString(_assets.Font, button.Text, Vector2.Round(textPosition), _settings.TextColor);
        }
    }
}
