using System;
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
    }
}
