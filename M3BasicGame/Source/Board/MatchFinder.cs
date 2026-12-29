using System;
using System.Collections.Generic;
using System.Linq;
using M3BasicGame.Components;
using M3BasicGame.Settings;

namespace M3BasicGame.Board;

public static class MatchFinder
{
    public static List<Match> Find(BoardSettings settings, Func<Cell, int?> kindAt)
    {
        var matches = new List<Match>();

        for (var line = 0; line < settings.Size; line++)
        {
            var index = line;
            CollectMatches(settings, position => new Cell(position, index), isHorizontal: true, kindAt, matches);
            CollectMatches(settings, position => new Cell(index, position), isHorizontal: false, kindAt, matches);
        }

        return matches;
    }

    private static void CollectMatches(
        BoardSettings settings,
        Func<int, Cell> cellAt,
        bool isHorizontal,
        Func<Cell, int?> kindAt,
        List<Match> matches)
    {
        var start = 0;
        for (var position = 1; position <= settings.Size; position++)
        {
            if (position < settings.Size
                && kindAt(cellAt(start)) is { } kind
                && kindAt(cellAt(position)) == kind)
                continue;

            if (position - start >= settings.MinMatchLength)
                matches.Add(new Match(
                    Enumerable.Range(start, position - start).Select(cellAt).ToList(), isHorizontal));

            start = position;
        }
    }
}
