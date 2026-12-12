using MatchKitchen.Core.Matching;
using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using UnityEngine;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class BoardGestureTests
    {
        [Test]
        public void TwoTapsRequestASwapWithoutMutatingTheBoard()
        {
            var board = MakeBoard("TLT", ".T.");
            var input = new BoardGesture(board);
            input.Press(new Vector2(0, 0.5f));
            Assert.That(input.Release(new Vector2(0.08f, 0.52f)), Is.Null);
            Assert.That(input.Selected, Is.EqualTo(P(1, 1)));
            input.Press(new Vector2(0, -0.5f));
            var move = input.Release(new Vector2(0, -0.5f)).Value;

            Assert.That(move.From, Is.EqualTo(P(1, 1)));
            Assert.That(move.To, Is.EqualTo(P(1, 0)));
            Assert.That(input.Selected, Is.Null);
            Assert.That(board.GetTile(move.From), Is.EqualTo("lettuce"));
            Assert.That(SwapResolver.TrySwap(board, move.From, move.To).Accepted, Is.True);
        }

        [Test]
        public void TappingDistantTileChangesSelectionAndTappingAgainClearsIt()
        {
            var input = new BoardGesture(MakeBoard("TLT"));
            input.Press(Vector2.left);
            input.Release(Vector2.left);
            input.Press(Vector2.right);
            Assert.That(input.Release(Vector2.right), Is.Null);
            Assert.That(input.Selected, Is.EqualTo(P(2, 0)));
            input.Press(Vector2.right);
            Assert.That(input.Release(Vector2.right), Is.Null);
            Assert.That(input.Selected, Is.Null);
        }

        [Test]
        public void TopRowSwipeOnEightByEightBoardCanMatchAfterARejectedAttempt()
        {
            var board = MakeBoard("TLT.....", ".T......", "........", "........",
                "........", "........", "........", "........");
            var input = new BoardGesture(board);
            var lettuce = new Vector2(-2.5f, 3.5f);
            input.Press(lettuce);
            var invalid = input.Release(lettuce + Vector2.left).Value;
            Assert.That(SwapResolver.TrySwap(board, invalid.From, invalid.To).Accepted, Is.False);
            Assert.That(input.Selected, Is.Null);

            input.Press(lettuce);
            var valid = input.Release(lettuce + Vector2.down * 0.4f).Value;
            Assert.That(valid.From, Is.EqualTo(P(1, 7)));
            Assert.That(valid.To, Is.EqualTo(P(1, 6)));
            Assert.That(SwapResolver.TrySwap(board, valid.From, valid.To).Accepted, Is.True);
        }

        [Test]
        public void LongSwipeUsesOnlyFirstNeighborOnDominantAxis()
        {
            var input = new BoardGesture(MakeBoard("TLTL"));
            input.Press(new Vector2(1.5f, 0));
            var move = input.Release(new Vector2(-1.45f, 0.12f)).Value;
            Assert.That(move.From, Is.EqualTo(P(3, 0)));
            Assert.That(move.To, Is.EqualTo(P(2, 0)));
        }

        [Test]
        public void DiagonalSwipeAndInterruptedPressDoNotMakeMoves()
        {
            var input = new BoardGesture(MakeBoard("TL", "LT"));
            var start = new Vector2(-0.5f, -0.5f);
            input.Press(start);
            Assert.That(input.Release(-start), Is.Null);
            input.Press(start);
            input.Cancel();
            Assert.That(input.Release(start + Vector2.up), Is.Null);
            Assert.That(input.Selected, Is.Null);
        }

        [Test]
        public void FrameBlockedAndEmptyCellsCannotBeSelectedOrTargeted()
        {
            var input = new BoardGesture(MakeBoard("T#L."));
            foreach (float x in new[] { -2.1f, -0.5f, 1.5f, 2f })
            {
                var point = new Vector2(x, 0);
                input.Press(point);
                Assert.That(input.Release(point), Is.Null);
                Assert.That(input.Selected, Is.Null);
            }

            input.Press(new Vector2(-1.5f, 0));
            Assert.That(input.Release(new Vector2(-0.5f, 0)), Is.Null);
            input.Press(new Vector2(0.5f, 0));
            Assert.That(input.Release(new Vector2(1.5f, 0)), Is.Null);
            Assert.That(input.Selected, Is.Null);
        }
    }
}
