using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Core.Matching
{
    public enum SwapFailure
    {
        None,
        OutsideBoard,
        NotAdjacent,
        BlockedCell,
        EmptyCell,
        SameIngredient,
        NoMatch
    }

    public sealed class SwapResult
    {
        public SwapFailure Failure { get; }
        public bool Accepted => Failure == SwapFailure.None;

        // All matching cells after a successful swap, in MatchFinder order.
        public IReadOnlyList<CellPosition> Matches { get; }

        internal SwapResult(SwapFailure failure)
        {
            Failure = failure;
            Matches = Array.Empty<CellPosition>();
        }

        internal SwapResult(IReadOnlyList<CellPosition> matches)
        {
            Failure = SwapFailure.None;
            Matches = matches;
        }
    }
}
