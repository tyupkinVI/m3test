using System.Collections.Generic;

namespace M3BasicGame.Components;

/// <summary>Ряд одинаковых элементов.</summary>
public sealed record Match(IReadOnlyList<Cell> Cells, bool IsHorizontal);

/// <summary>На поле найдены ряды, их элементы уже исчезают. Событие живёт до конца кадра.</summary>
public record struct MatchesFound(IReadOnlyList<Match> Matches);
