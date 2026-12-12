using System;
using System.Collections.Generic;
using MatchKitchen.Core.Matching;

namespace MatchKitchen.Core.Board
{
    public static class BoardResolver
    {
        public static ClearResult ClearMatches(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            // Finish both scans before removing anything. Intersections occur only once.
            var matches = MatchFinder.Find(board);
            if (matches.Count == 0) return ClearResult.Empty;

            var removed = new ClearedTile[matches.Count];
            for (int i = 0; i < matches.Count; i++)
            {
                var cell = matches[i];
                removed[i] = new ClearedTile(cell, board.RemoveTile(cell));
            }
            return new ClearResult(removed);
        }

        public static IReadOnlyList<TileFall> ApplyGravity(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            var layout = board.Definition;
            var falls = new List<TileFall>();
            for (int x = 0; x < layout.Width; x++)
            {
                // The next tile belongs at the lowest free row in this segment.
                int nextRow = 0;
                for (int y = 0; y < layout.Height; y++)
                {
                    var from = new CellPosition(x, y);
                    if (!layout.IsPlayable(from))
                    {
                        nextRow = y + 1;
                        continue;
                    }

                    string ingredient = board.GetTile(from);
                    if (ingredient == null) continue;

                    if (nextRow < y)
                    {
                        var to = new CellPosition(x, nextRow);
                        board.PlaceTile(to, ingredient);
                        board.RemoveTile(from);
                        falls.Add(new TileFall(ingredient, from, to));
                    }
                    nextRow++;
                }
            }
            return falls.AsReadOnly();
        }
    }
}
