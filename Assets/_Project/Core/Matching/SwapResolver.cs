using System;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Core.Matching
{
    public static class SwapResolver
    {
        public static SwapResult TrySwap(BoardState board, CellPosition from, CellPosition to)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            var layout = board.Definition;
            if (!layout.Contains(from) || !layout.Contains(to))
                return new SwapResult(SwapFailure.OutsideBoard);

            // Manhattan distance 1 means exactly one horizontal or vertical step.
            if (Math.Abs(from.X - to.X) + Math.Abs(from.Y - to.Y) != 1)
                return new SwapResult(SwapFailure.NotAdjacent);
            if (!layout.IsPlayable(from) || !layout.IsPlayable(to))
                return new SwapResult(SwapFailure.BlockedCell);

            string first = board.GetTile(from);
            string second = board.GetTile(to);
            if (first == null || second == null) return new SwapResult(SwapFailure.EmptyCell);
            if (first == second) return new SwapResult(SwapFailure.SameIngredient);

            board.ExchangeTiles(from, to);
            bool keepSwap = false;
            try
            {
                var matches = MatchFinder.Find(board);
                foreach (var cell in matches)
                {
                    // A pre-existing match elsewhere cannot make this move legal.
                    if (!cell.Equals(from) && !cell.Equals(to)) continue;
                    keepSwap = true;
                    return new SwapResult(matches);
                }
                return new SwapResult(SwapFailure.NoMatch);
            }
            finally
            {
                if (!keepSwap) board.ExchangeTiles(from, to);
            }
        }
    }
}
