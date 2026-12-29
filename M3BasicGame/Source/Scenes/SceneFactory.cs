using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;
using M3BasicGame.Systems;

namespace M3BasicGame.Scenes;

/// <summary>Собирает сцены: создаёт начальные сущности и задаёт набор и порядок систем.</summary>
public sealed class SceneFactory
{
    private readonly GameAssets _assets;
    private readonly GameSettings _settings;
    private readonly Random _random;

    public SceneFactory(GameAssets assets, GameSettings settings, Random random)
    {
        _assets = assets;
        _settings = settings;
        _random = random;
    }

    public Scene Create(SceneId id) => id switch
    {
        SceneId.MainMenu => CreateMainMenu(),
        SceneId.Game => CreateGame(),
        _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
    };

    private Scene CreateMainMenu()
    {
        var window = _settings.Window;
        var button = _settings.Menu.PlayButton;
        var bounds = new Rectangle(
            (window.Width - button.Width) / 2, (window.Height - button.Height) / 2, button.Width, button.Height);
        var world = new World();
        world.Set(world.Create(), new Button(bounds, button.Text, SceneId.Game));

        return new Scene(world, [new ButtonSystem()], [new ButtonDrawSystem(_assets, button)]);
    }

    private Scene CreateGame()
    {
        var board = _settings.Board;
        var bonuses = _settings.Bonuses;
        var animation = _settings.Animation;
        var gameplay = new GameplayFactory(_settings, _random);
        var layout = gameplay.Layout;

        return new Scene(
            gameplay.CreateWorld(),
            gameplay.CreateSystems(),
            [
                new CellDrawSystem(_assets, layout, board),
                new BlastLightDrawSystem(_assets, layout, board, bonuses.Bomb),
                new PieceDrawSystem(_assets, layout, board, bonuses),
                new ShatterDrawSystem(_assets, layout, board, animation.Shatter),
                new ExplosionDrawSystem(_assets, layout, board, bonuses.Bomb),
                new DestroyerTrailDrawSystem(_assets, layout, board, bonuses.Line, animation.Destroyer),
                new DestroyerDrawSystem(_assets, layout, board, bonuses.Line),
                new HudDrawSystem(_assets, _settings.Hud, _settings.Window.Width),
                new GameOverDrawSystem(_assets, layout, _settings.GameOver),
                new ButtonDrawSystem(_assets, _settings.GameOver.OkButton)
            ]);
    }
}
