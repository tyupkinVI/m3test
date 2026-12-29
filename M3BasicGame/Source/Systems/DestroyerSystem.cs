using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Уничтожает элементы, над которыми пролетели Разрушители, и убирает долетевших до края поля.</summary>
public sealed class DestroyerSystem : IUpdateSystem
{
    private readonly int _boardSize;
    private readonly float _vanishDuration;

    public DestroyerSystem(BoardSettings board, AnimationSettings animation)
    {
        _boardSize = board.Size;
        _vanishDuration = animation.VanishDuration;
    }

    public void Update(World world, in Frame frame)
    {
        if (!world.Any<Destroyer>())
            return;

        var grid = new BoardGrid(world, _boardSize);
        foreach (var entity in world.Query<Destroyer, Transform>())
        {
            ref var destroyer = ref world.Get<Destroyer>(entity);
            var position = world.Get<Transform>(entity).Position;
            var reachedCells = (int)MathF.Round(Vector2.Distance(destroyer.Origin.ToVector2(), position));

            // За один кадр можно пролететь несколько клеток, пропускать их нельзя.
            while (destroyer.PassedCells < reachedCells)
            {
                destroyer.PassedCells++;
                var cell = new Cell(
                    destroyer.Origin.Column + destroyer.ColumnStep * destroyer.PassedCells,
                    destroyer.Origin.Row + destroyer.RowStep * destroyer.PassedCells);

                if (BoardGrid.Contains(cell, _boardSize) && grid[cell] is { } piece)
                    world.Set(piece, new Vanishing(_vanishDuration));
            }

            if (!world.Has<Movement>(entity))
                world.Destroy(entity);
        }
    }
}
