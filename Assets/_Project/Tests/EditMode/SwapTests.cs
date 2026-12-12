using static MatchKitchen.Tests.TestBoard;
using System.Collections.Generic;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using NUnit.Framework;

namespace MatchKitchen.Tests
{
    public class SwapTests
    {
        [Test]
        public void VerticalSwapMakesHorizontalMatchAtDestination()
        {
            var board = MakeBoard(".L.", "LTL");
            var result = SwapResolver.TrySwap(board, P(1, 1), P(1, 0));

            Assert.That(result.Accepted, Is.True);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(1, 0)), Is.EqualTo("lettuce"));
            Assert.That(result.Matches, Is.EquivalentTo(new[] { P(0, 0), P(1, 0), P(2, 0) }));
        }

        [Test]
        public void HorizontalSwapCanMatchAtSourceOnly()
        {
            var board = MakeBoard("T.", "LT", "T.");
            var result = SwapResolver.TrySwap(board, P(0, 1), P(1, 1));

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.Matches, Is.EquivalentTo(new[] { P(0, 0), P(0, 1), P(0, 2) }));
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("lettuce"));
        }

        [Test]
        public void OneSwapCanCompleteTwoRows()
        {
            var board = MakeBoard("TLT", "LTL");
            var result = SwapResolver.TrySwap(board, P(1, 0), P(1, 1));

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.Matches, Is.EquivalentTo(new[]
                { P(0, 0), P(1, 0), P(2, 0), P(0, 1), P(1, 1), P(2, 1) }));
        }

        [Test]
        public void TShapeCountsFiveTilesRegardlessOfSelectionOrder()
        {
            var forward = MakeBoard(".....", "..L..", ".LTL.", "..L..", "..L..");
            var reverse = forward.Definition.CreateState();
            var center = P(2, 2);
            var above = P(2, 3);

            var a = SwapResolver.TrySwap(forward, center, above);
            var b = SwapResolver.TrySwap(reverse, above, center);

            Assert.That(a.Accepted && b.Accepted, Is.True);
            Assert.That(a.Matches, Is.EquivalentTo(new[] { P(2, 0), P(2, 1), P(1, 2), center, P(3, 2) }));
            Assert.That(b.Matches, Is.EqualTo(a.Matches));
            Assert.That(Snapshot(reverse), Is.EqualTo(Snapshot(forward)));
        }

        [Test]
        public void NoMatchRestoresBoardAndLeavesNextAttemptPlayable()
        {
            var board = MakeBoard(".L.", "LTL");
            Reject(board, P(0, 0), P(1, 0), SwapFailure.NoMatch);
            Assert.That(SwapResolver.TrySwap(board, P(1, 0), P(1, 1)).Accepted, Is.True);
        }

        [Test]
        public void UnrelatedExistingMatchDoesNotValidateTheSwap()
        {
            Reject(MakeBoard("TTT", "...", "LT."), P(0, 0), P(1, 0), SwapFailure.NoMatch);
        }

        [Test]
        public void SameIngredientIsRejectedEvenInAnExistingRun()
        {
            Reject(MakeBoard("LLL"), P(1, 0), P(2, 0), SwapFailure.SameIngredient);
        }

        [Test]
        public void SameCellDiagonalAndDistantCellsAreRejected()
        {
            var board = MakeBoard("L.T", "LTL");
            Reject(board, P(0, 0), P(0, 0), SwapFailure.NotAdjacent);
            Reject(board, P(0, 1), P(1, 0), SwapFailure.NotAdjacent);
            Reject(board, P(0, 1), P(2, 1), SwapFailure.NotAdjacent);
        }

        [Test]
        public void BoundsAreCheckedBeforeReadingTilesOrComputingDistance()
        {
            var board = MakeBoard("LT");
            Reject(board, P(int.MinValue, 0), P(0, 0), SwapFailure.OutsideBoard);
            Reject(board, P(1, 0), P(2, 0), SwapFailure.OutsideBoard);
        }

        [Test]
        public void EmptyAndBlockedCellsCannotParticipateInEitherDirection()
        {
            var board = MakeBoard("#T.");
            Reject(board, P(0, 0), P(1, 0), SwapFailure.BlockedCell);
            Reject(board, P(1, 0), P(0, 0), SwapFailure.BlockedCell);
            Reject(board, P(1, 0), P(2, 0), SwapFailure.EmptyCell);
            Reject(board, P(2, 0), P(1, 0), SwapFailure.EmptyCell);
        }

        private static void Reject(BoardState board, CellPosition from, CellPosition to, SwapFailure expected)
        {
            var before = Snapshot(board);
            var result = SwapResolver.TrySwap(board, from, to);
            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Failure, Is.EqualTo(expected));
            Assert.That(result.Matches, Is.Empty);
            Assert.That(Snapshot(board), Is.EqualTo(before));
        }

        private static string[] Snapshot(BoardState board)
        {
            var tiles = new List<string>();
            for (int y = 0; y < board.Definition.Height; y++)
            for (int x = 0; x < board.Definition.Width; x++)
                tiles.Add(board.GetTile(P(x, y)));
            return tiles.ToArray();
        }
    }
}
