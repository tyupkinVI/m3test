using System.Collections.Generic;

namespace M3BasicGame.Components;

public sealed record Match(IReadOnlyList<Cell> Cells, bool IsHorizontal);

public record struct MatchesFound(IReadOnlyList<Match> Matches);
