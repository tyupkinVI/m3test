using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Превращает клики по полю в выделение элемента, просьбу об обмене или срабатывание бонуса.</summary>
public sealed class SelectionSystem : IUpdateSystem
{
    private readonly BoardLayout _layout;
    private readonly int _boardSize;
    private readonly float _vanishDuration;

    public SelectionSystem(BoardLayout layout, BoardSettings board, AnimationSettings animation)
    {
        _layout = layout;
        _boardSize = board.Size;
        _vanishDuration = animation.VanishDuration;
    }

    public void Update(World world, in Frame frame)
    {
        if (!frame.IsClicked || world.Any<TimeUp>() || !BoardActivity.IsIdle(world))
            return;

        if (_layout.CellAt(frame.MousePosition) is not { } cell
            || new BoardGrid(world, _boardSize)[cell] is not { } clicked)
            return;

        var selected = FindSelected(world);
        BoardSelection.Clear(world);

        // Обмен важнее срабатывания: иначе бонус нельзя было бы передвинуть.
        if (selected is { } first && world.Get<GridPosition>(first).Cell.IsAdjacentTo(cell))
            world.Set(world.Create(), new SwapRequest(first, clicked, IsRevert: false));
        else if (world.Has<LineBonus>(clicked) || world.Has<BombBonus>(clicked))
            world.Set(clicked, new Vanishing(_vanishDuration));
        else if (selected is null)
            world.Set(clicked, new Selected());
    }

    private static Entity? FindSelected(World world)
    {
        foreach (var entity in world.Query<Selected>())
            return entity;

        return null;
    }
}
