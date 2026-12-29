using System.Collections.Generic;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Board;

public sealed class BoardGrid
{
    private readonly Entity?[,] _pieces;

    public BoardGrid(World world, int size)
    {
        _pieces = new Entity?[size, size];

        foreach (var entity in world.Query<Piece, GridPosition>())
        {
            if (world.Has<Vanishing>(entity))
                continue;

            var cell = world.Get<GridPosition>(entity).Cell;
            _pieces[cell.Column, cell.Row] = entity;
        }
    }

    public Entity? this[Cell cell] => _pieces[cell.Column, cell.Row];

    public static bool Contains(Cell cell, int size) =>
        cell.Column >= 0 && cell.Column < size && cell.Row >= 0 && cell.Row < size;

    public static IEnumerable<Cell> AllCells(int size)
    {
        for (var row = 0; row < size; row++)
        for (var column = 0; column < size; column++)
            yield return new Cell(column, row);
    }
}
