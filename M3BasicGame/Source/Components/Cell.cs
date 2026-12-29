using System;
using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public readonly record struct Cell(int Column, int Row)
{
    public bool IsAdjacentTo(Cell other) =>
        Math.Abs(Column - other.Column) + Math.Abs(Row - other.Row) == 1;

    public Vector2 ToVector2() => new(Column, Row);
}
