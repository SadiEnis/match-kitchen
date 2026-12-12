using MatchKitchen.Core.Matching;
using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using UnityEngine;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class SwapPlaybackTests
    {
        [Test]
        public void AcceptedMoveUpdatesBoardOnceAndEndsAtNeighbor()
        {
            var board = MakeBoard("TLT", ".T.");
            var swap = new SwapPlayback(board);
            Assert.That(swap.TryStart(P(1, 1), P(1, 0), 0.2f), Is.True);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            Assert.That(swap.Offset, Is.EqualTo(Vector3.zero));
            Assert.That(swap.InputLocked, Is.True);

            swap.Advance(0.1f);
            Assert.That(swap.Offset.y, Is.EqualTo(-0.5f).Within(0.001f));
            Assert.That(swap.Offset.x, Is.GreaterThan(0));
            swap.Advance(0.1f);
            Assert.That(swap.Offset, Is.EqualTo(Vector3.down));
            Assert.That(swap.IsAnimating, Is.False);
            Assert.That(swap.InputLocked, Is.True);
            Assert.That(swap.Result.Matches.Count, Is.EqualTo(3));
            Assert.That(swap.TryStart(P(0, 1), P(1, 1), 0.2f), Is.False);
        }

        [Test]
        public void RejectedSwapReturnsBeforeNextInputAndNeverChangesBoard()
        {
            var board = MakeBoard("TLT", ".T.");
            var swap = new SwapPlayback(board);
            Assert.That(swap.TryStart(P(0, 1), P(1, 1), 0.2f), Is.True);
            Assert.That(swap.Result.Failure, Is.EqualTo(SwapFailure.NoMatch));
            Assert.That(board.GetTile(P(0, 1)), Is.EqualTo("tomato"));
            swap.Advance(0.2f);
            Assert.That(swap.Offset, Is.EqualTo(Vector3.right));
            Assert.That(swap.Returning, Is.True);
            Assert.That(swap.TryStart(P(1, 1), P(1, 0), 0.2f), Is.False);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("lettuce"));

            swap.Advance(0.2f);
            Assert.That(swap.Offset, Is.EqualTo(Vector3.zero));
            Assert.That(swap.InputLocked, Is.False);
            Assert.That(swap.TryStart(P(1, 1), P(1, 0), 0.2f), Is.True);
        }

        [Test]
        public void MotionEasesAndRetracesSameArcAtDifferentFrameRates()
        {
            var swap = new SwapPlayback(MakeBoard("TL"));
            swap.TryStart(P(0, 0), P(1, 0), 1f);
            swap.Advance(0.25f);
            var outward = swap.Offset;
            Assert.That(outward.x, Is.InRange(0.01f, 0.24f));
            swap.Advance(1.5f);
            Assert.That(swap.Offset, Is.EqualTo(outward));
            swap.Advance(5f);
            Assert.That(swap.IsAnimating, Is.False);
            Assert.That(swap.Offset, Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void EmptyOrDistantTargetsDoNotStartPlayback()
        {
            var swap = new SwapPlayback(MakeBoard("T.L"));
            Assert.That(swap.TryStart(P(0, 0), P(1, 0), 0.2f), Is.False);
            Assert.That(swap.TryStart(P(0, 0), P(2, 0), 0.2f), Is.False);
            Assert.That(swap.InputLocked, Is.False);
        }

        [Test]
        public void IdenticalTilesReturnEvenWithZeroInspectorDuration()
        {
            var swap = new SwapPlayback(MakeBoard("TT"));
            Assert.That(swap.TryStart(P(1, 0), P(0, 0), 0f), Is.True);
            swap.Advance(1f);
            Assert.That(swap.Result.Failure, Is.EqualTo(SwapFailure.SameIngredient));
            Assert.That(swap.Offset, Is.EqualTo(Vector3.zero));
            Assert.That(swap.InputLocked, Is.False);
        }
    }
}
