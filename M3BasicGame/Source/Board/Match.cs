using System.Collections.Generic;

namespace M3BasicGame.Board;

/// <summary>Ряд одинаковых элементов.</summary>
public sealed record Match(IReadOnlyList<Cell> Cells, bool IsHorizontal);
