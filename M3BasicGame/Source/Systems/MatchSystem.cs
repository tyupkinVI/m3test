using System.Linq;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Когда поле остановилось, ищет ряды и запускает их исчезновение.</summary>
public sealed class MatchSystem : IUpdateSystem
{
    private readonly BoardSettings _board;

    public MatchSystem(BoardSettings board) => _board = board;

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

        var grid = new BoardGrid(world, _board.Size);
        var matches = MatchFinder.Find(
            _board, cell => grid[cell] is { } piece ? world.Get<Piece>(piece).Kind : null);
        if (matches.Count == 0)
            return;

        foreach (var cell in matches.SelectMany(match => match.Cells).Distinct())
            if (grid[cell] is { } piece)
                world.Set(piece, new Vanishing());

        world.Set(world.Create(), new MatchesFound(matches));
    }
}
