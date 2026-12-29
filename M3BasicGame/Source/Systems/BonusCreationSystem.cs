using System.Collections.Generic;
using System.Linq;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Создаёт бонусы на месте длинных и пересёкшихся рядов.</summary>
public sealed class BonusCreationSystem : IUpdateSystem
{
    private readonly PieceFactory _pieceFactory;
    private readonly BonusSettings _bonuses;

    public BonusCreationSystem(PieceFactory pieceFactory, BonusSettings bonuses)
    {
        _pieceFactory = pieceFactory;
        _bonuses = bonuses;
    }

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<MatchesFound>())
        {
            CreateBonuses(world, world.Get<MatchesFound>(entity).Matches);
            world.Destroy(entity);
        }
    }

    private void CreateBonuses(World world, IReadOnlyList<Match> matches)
    {
        // Ряды ищутся, только когда поле стоит, поэтому сейчас исчезают лишь их элементы.
        var pieces = world.Query<Vanishing, GridPosition>()
            .ToDictionary(piece => world.Get<GridPosition>(piece).Cell);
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
            var cell = match.Cells.MaxBy(cell => GetLastMoveNumber(world, pieces[cell]));

            if (match.Cells.Count >= _bonuses.Bomb.MatchLength)
                _pieceFactory.CreateBombBonus(world, cell, GetKind(cell));
            else if (match.Cells.Count == _bonuses.Line.MatchLength)
                _pieceFactory.CreateLineBonus(world, cell, GetKind(cell), match.IsHorizontal);
        }

        int GetKind(Cell cell) => world.Get<Piece>(pieces[cell]).Kind;
    }

    private static long GetLastMoveNumber(World world, Entity piece) =>
        world.Has<LastMove>(piece) ? world.Get<LastMove>(piece).Number : 0;
}
