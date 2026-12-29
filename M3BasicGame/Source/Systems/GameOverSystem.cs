using Microsoft.Xna.Framework;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Scenes;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Когда время вышло и последний ход доигран, показывает сообщение с кнопкой возврата в меню.</summary>
public sealed class GameOverSystem : IUpdateSystem
{
    private readonly BoardLayout _layout;
    private readonly GameOverSettings _settings;

    public GameOverSystem(BoardLayout layout, GameOverSettings settings)
    {
        _layout = layout;
        _settings = settings;
    }

    public void Update(World world, in Frame frame)
    {
        if (!world.Any<TimeUp>() || world.Any<GameOverMessage>() || !BoardActivity.IsIdle(world))
            return;

        BoardSelection.Clear(world);

        var center = _layout.Bounds.Center;
        var panel = new Rectangle(
            center.X - _settings.PanelWidth / 2, center.Y - _settings.PanelHeight / 2,
            _settings.PanelWidth, _settings.PanelHeight);
        world.Set(world.Create(), new GameOverMessage(panel));

        // Кнопка — по центру нижней половины панели, текст рисуется в верхней.
        var button = _settings.OkButton;
        var buttonBounds = new Rectangle(
            center.X - button.Width / 2, center.Y + (_settings.PanelHeight / 2 - button.Height) / 2,
            button.Width, button.Height);
        world.Set(world.Create(), new Button(buttonBounds, button.Text, SceneId.MainMenu)
        {
            ClickDelay = _settings.ClickDelay
        });
    }
}
