using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Опускает элементы на пустые места и осыпает новые из-за верхнего края поля.</summary>
public sealed class GravitySystem : IUpdateSystem
{
    private readonly PieceFactory _pieceFactory;
    private readonly int _boardSize;
    private readonly float _oneCellFallDuration;

    public GravitySystem(PieceFactory pieceFactory, BoardSettings board, AnimationSettings animation)
    {
        _pieceFactory = pieceFactory;
        _boardSize = board.Size;
        _oneCellFallDuration = animation.OneCellFallDuration;
    }

    public void Update(World world, in Frame frame)
    {
        if (BoardActivity.IsAnimating(world))
            return;

        var grid = new BoardGrid(world, _boardSize);
        for (var column = 0; column < _boardSize; column++)
        {
            var emptyCount = DropPieces(world, grid, column);
            SpawnPieces(world, column, emptyCount);
        }
    }

    /// <returns>Количество пустых клеток, оставшихся наверху столбца.</returns>
    private int DropPieces(World world, BoardGrid grid, int column)
    {
        var emptyCount = 0;
        for (var row = _boardSize - 1; row >= 0; row--)
        {
            if (grid[new Cell(column, row)] is not { } piece)
                emptyCount++;
            else if (emptyCount > 0)
                Drop(world, piece, new Cell(column, row + emptyCount));
        }

        return emptyCount;
    }

    private void SpawnPieces(World world, int column, int count)
    {
        for (var row = 0; row < count; row++)
        {
            var cell = new Cell(column, row);
            var piece = _pieceFactory.CreateRandom(world, cell, cell.ToVector2() - new Vector2(0, count));
            Drop(world, piece, cell);
        }
    }

    private void Drop(World world, Entity piece, Cell target)
    {
        var from = world.Get<Transform>(piece).Position;
        var to = target.ToVector2();

        // Одинаковое ускорение у всех элементов: они не обгоняют друг друга в столбце.
        var duration = _oneCellFallDuration * MathF.Sqrt(to.Y - from.Y);

        world.Set(piece, new GridPosition(target));
        world.Set(piece, new Movement(from, to, duration, Easing.Accelerate));
    }
}
