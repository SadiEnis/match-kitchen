using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Core.Matching
{
    public static class MatchFinder
    {
        private const int MinimumLength = 3;

        // A scan never changes the board. Intersections share one mark.
        public static IReadOnlyList<CellPosition> Find(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            var layout = board.Definition;
            var matched = new bool[layout.Width, layout.Height];
            for (int y = 0; y < layout.Height; y++)
                ScanLine(board, matched, 0, y, 1, 0, layout.Width);
            for (int x = 0; x < layout.Width; x++)
                ScanLine(board, matched, x, 0, 0, 1, layout.Height);

            // Stable order for subsequent collection and animation steps.
            var cells = new List<CellPosition>();
            for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
                if (matched[x, y]) cells.Add(new CellPosition(x, y));

            return cells.AsReadOnly();
        }

        private static void ScanLine(BoardState board, bool[,] matched,
            int x, int y, int dx, int dy, int length)
        {
            string previous = null;
            int run = 0;
            for (int i = 0; i < length; i++, x += dx, y += dy)
            {
                // Both empty and blocked cells have no tile and break the run.
                string tile = board.GetTile(new CellPosition(x, y));
                if (tile == null) run = 0;
                else if (tile == previous) run++;
                else run = 1;
                previous = tile;

                if (run == MinimumLength)
                {
                    // The first two tiles only qualify when the third appears.
                    for (int offset = 1; offset < MinimumLength; offset++)
                        matched[x - offset * dx, y - offset * dy] = true;
                }
                if (run >= MinimumLength) matched[x, y] = true;
            }
        }
    }
}
