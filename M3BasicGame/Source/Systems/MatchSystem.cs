using System.Collections.Generic;
using System.Linq;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Когда поле остановилось, запускает исчезновение рядов и создаёт бонусы, а обмен, не давший ряда, отменяет.</summary>
public sealed class MatchSystem : IUpdateSystem
{
    private readonly PieceFactory _pieceFactory;
    private readonly BoardSettings _board;
    private readonly BonusSettings _bonuses;
    private readonly float _vanishDuration;

    public MatchSystem(
        PieceFactory pieceFactory, BoardSettings board, BonusSettings bonuses, AnimationSettings animation)
    {
        _pieceFactory = pieceFactory;
        _bonuses = bonuses;
        _board = board;
        _vanishDuration = animation.VanishDuration;
    }

    public void Update(World world, in Frame frame)
    {
        if (BoardActivity.IsAnimating(world))
        {
            foreach (var entity in world.Query<MatchesPaused>())
                world.Destroy(entity);

            return;
        }

        if (world.Any<MatchesPaused>())
            return;

        var hasMatches = VanishMatches(world);

        foreach (var entity in world.Query<UnconfirmedSwap>())
        {
            // До обмена рядов на поле не было, поэтому любой ряд содержит один из двух элементов.
            var swap = world.Get<UnconfirmedSwap>(entity);
            world.Destroy(entity);

            if (!hasMatches)
                world.Set(world.Create(), new SwapRequest(swap.First, swap.Second, IsRevert: true));
        }
    }

    private bool VanishMatches(World world)
    {
        var grid = new BoardGrid(world, _board.Size);
        var matches = MatchFinder.Find(
            _board, cell => grid[cell] is { } piece ? world.Get<Piece>(piece).Kind : null);

        foreach (var cell in matches.SelectMany(match => match.Cells).Distinct())
            world.Set(grid[cell]!.Value, new Vanishing(_vanishDuration));

        CreateBonuses(world, grid, matches);
        return matches.Count > 0;
    }

    private void CreateBonuses(World world, BoardGrid grid, List<Match> matches)
    {
        var crossed = new HashSet<Match>();

        foreach (var horizontal in matches.Where(match => match.IsHorizontal))
        foreach (var vertical in matches.Where(match => !match.IsHorizontal))
        foreach (var cell in horizontal.Cells.Intersect(vertical.Cells))
        {
            _pieceFactory.CreateBombBonus(world, cell, GetKind(cell));
            crossed.Add(horizontal);
            crossed.Add(vertical);
        }

        // Пересёкшиеся ряды уже дали Bomb, поэтому других бонусов не создают.
        foreach (var match in matches.Where(match => !crossed.Contains(match)))
        {
            var cell = match.Cells.MaxBy(cell => GetLastMoveNumber(world, grid[cell]!.Value));

            if (match.Cells.Count >= _bonuses.Bomb.MatchLength)
                _pieceFactory.CreateBombBonus(world, cell, GetKind(cell));
            else if (match.Cells.Count == _bonuses.Line.MatchLength)
                _pieceFactory.CreateLineBonus(world, cell, GetKind(cell), match.IsHorizontal);
        }

        int GetKind(Cell cell) => world.Get<Piece>(grid[cell]!.Value).Kind;
    }

    private static long GetLastMoveNumber(World world, Entity piece) =>
        world.Has<LastMove>(piece) ? world.Get<LastMove>(piece).Number : 0;
}
