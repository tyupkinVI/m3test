using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using M3BasicGame.Board;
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
        SceneId.MainMenu => CreateMainMenu(new World()),
        SceneId.Game => CreateGame(new World()),
        _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
    };

    private Scene CreateMainMenu(World world)
    {
        var window = _settings.Window;
        var button = _settings.Menu.PlayButton;
        var bounds = new Rectangle(
            (window.Width - button.Width) / 2, (window.Height - button.Height) / 2, button.Width, button.Height);
        world.Set(world.Create(), new Button(bounds, button.Text, SceneId.Game));

        return new Scene(world, [new ButtonSystem()], [new ButtonDrawSystem(_assets, button)]);
    }

    private Scene CreateGame(World world)
    {
        var board = _settings.Board;
        var bonuses = _settings.Bonuses;
        var animation = _settings.Animation;
        var layout = new BoardLayout(_settings.Window.Size, _settings.Hud.Height, board);
        var pieceFactory = new PieceFactory(board, _random);
        pieceFactory.FillBoard(world);

        var session = world.Create();
        world.Set(session, new Score());
        world.Set(session, new Countdown(_settings.Rules.GameDuration));
        world.Set(session, new BoardShake());

        // Порядок важен: сначала завершаются анимации, затем поле реагирует на их результат,
        // и только если оно успокоилось, принимается клик игрока или заканчивается игра.
        // Бонусы и очки идут после клика, потому что клик тоже запускает бонусы.
        List<IUpdateSystem> updateSystems =
        [
            new CountdownSystem(),
            new MovementSystem(),
            new VanishingSystem(),
            new BombChargeSystem(bonuses.Bomb.Effect),
            new ThrownSystem(bonuses.Bomb.Effect),
            new DestroyerTrailSystem(animation.Destroyer),
            new DestroyerSystem(board, animation),
            new BlastSystem(bonuses.Bomb.Effect),
            new ExplosionSystem(board, bonuses.Bomb, animation),
            new GravitySystem(pieceFactory, board, animation),
            new MatchSystem(pieceFactory, board, bonuses, animation),
            new SelectionAnimationSystem(animation.Selection),
            new SelectionSystem(layout, board, animation),
            new LineBonusSystem(board, animation),
            new BombBonusSystem(bonuses.Bomb),
            new ShatterSystem(animation.Shatter),
            new ScoreSystem(_settings.Rules),
            new SwapSystem(animation),
            new ButtonSystem(),
            new GameOverSystem(layout, _settings.GameOver)
        ];

        if (_settings.Cheats.ChangePieceOnRightClick)
            updateSystems.Add(new ChangePieceCheatSystem(layout, board));

        return new Scene(
            world,
            updateSystems,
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
