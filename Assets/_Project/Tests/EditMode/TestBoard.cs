using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Tests
{
    internal static class TestBoard
    {
        internal static CellPosition P(int x, int y) => new CellPosition(x, y);

        // Rows are written top to bottom, just as they appear in the window.
        internal static BoardState MakeBoard(params string[] rows)
        {
            var holes = new List<CellPosition>();
            var tiles = new Dictionary<CellPosition, string>();
            for (int row = 0; row < rows.Length; row++)
            for (int x = 0; x < rows[row].Length; x++)
            {
                var position = P(x, rows.Length - 1 - row);
                switch (rows[row][x])
                {
                    case '#': holes.Add(position); break;
                    case 'L': tiles.Add(position, "lettuce"); break;
                    case 'T': tiles.Add(position, "tomato"); break;
                    case '.': break;
                    default: throw new System.ArgumentException("Unknown test tile.");
                }
            }
            return new BoardDefinition(rows[0].Length, rows.Length, holes, tiles).CreateState();
        }
    }
}
