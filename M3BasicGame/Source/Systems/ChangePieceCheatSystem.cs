using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Чит: правый клик меняет разновидность элемента на следующую.</summary>
public sealed class ChangePieceCheatSystem : IUpdateSystem
{
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;

    public ChangePieceCheatSystem(BoardLayout layout, BoardSettings board)
    {
        _layout = layout;
        _board = board;
    }

    public void Update(World world, in Frame frame)
    {
        if (!frame.IsRightClicked || world.Any<TimeUp>() || !BoardActivity.IsIdle(world))
            return;

        if (_layout.CellAt(frame.MousePosition) is not { } cell
            || new BoardGrid(world, _board.Size)[cell] is not { } clicked)
            return;

        ref var piece = ref world.Get<Piece>(clicked);
        piece.Kind = (piece.Kind + 1) % _board.KindCount;

        // Иначе случайный ряд, возникший при переборе разновидностей, сломал бы расстановку.
        if (!world.Any<MatchesPaused>())
            world.Set(world.Create(), new MatchesPaused());
    }
}
