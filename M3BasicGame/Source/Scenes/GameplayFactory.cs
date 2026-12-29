using System;
using System.Collections.Generic;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;
using M3BasicGame.Systems;

namespace M3BasicGame.Scenes;

/// <summary>Собирает игровую логику без отрисовки: ей не нужны ни окно, ни графика.</summary>
public sealed class GameplayFactory
{
    private readonly GameSettings _settings;
    private readonly PieceFactory _pieceFactory;

    public GameplayFactory(GameSettings settings, Random random)
    {
        _settings = settings;
        _pieceFactory = new PieceFactory(settings.Board, random);
        Layout = new BoardLayout(settings.Window.Size, settings.Hud.Height, settings.Board);
    }

    public BoardLayout Layout { get; }

    /// <summary>Мир в начале игры: заполненное поле, очки и время.</summary>
    public World CreateWorld()
    {
        var world = new World();
        _pieceFactory.FillBoard(world);

        var session = world.Create();
        world.Set(session, new Score());
        world.Set(session, new Countdown(_settings.Rules.GameDuration));
        world.Set(session, new BoardShake());
        world.Set(session, new MoveCounter());

        return world;
    }

    public IReadOnlyList<IUpdateSystem> CreateSystems()
    {
        var board = _settings.Board;
        var bonuses = _settings.Bonuses;
        var animation = _settings.Animation;

        // Порядок важен: сначала завершаются анимации, затем поле реагирует на их результат,
        // и только если оно успокоилось, принимается клик игрока или заканчивается игра.
        // Бонусы и очки идут после клика, потому что клик тоже запускает бонусы.
        List<IUpdateSystem> systems =
        [
            new CountdownSystem(),
            new MovementSystem(),
            new LifetimeSystem(),
            new VanishingSystem(animation),
            new BombChargeSystem(bonuses.Bomb.Effect),
            new ThrownSystem(bonuses.Bomb.Effect),
            new DestroyerTrailSystem(animation.Destroyer),
            new DestroyerSystem(board),
            new BoardShakeSystem(bonuses.Bomb.Effect),
            new ExplosionSystem(board, bonuses.Bomb),
            new GravitySystem(_pieceFactory, board, animation),
            new MatchSystem(board),
            new SwapConfirmationSystem(),
            new BonusCreationSystem(_pieceFactory, bonuses),
            new SelectionAnimationSystem(animation.Selection),
            new SelectionSystem(Layout, board),
            new LineBonusSystem(board, animation),
            new BombBonusSystem(bonuses.Bomb),
            new ShatterSystem(animation.Shatter),
            new ScoreSystem(_settings.Rules),
            new SwapSystem(animation),
            new ButtonSystem(),
            new GameOverSystem(Layout, _settings.GameOver)
        ];

        if (_settings.Cheats.ChangePieceOnRightClick)
            systems.Add(new ChangePieceCheatSystem(Layout, board));

        return systems;
    }
}
