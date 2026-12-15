using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class GravityPlaybackTests
    {
        [Test]
        public void GravityStartsOnceAfterClearAndKeepsInputLocked()
        {
            var board = MakeBoard(".T.", "LTL", ".L.");
            var swap = new SwapPlayback(board);
            Assert.That(swap.BeginGravity(1f, 0f), Is.Null);
            swap.TryStart(P(1, 0), P(1, 1), 0.2f);
            swap.Advance(0.2f);
            var clear = swap.BeginClear(0.25f);
            Assert.That(swap.BeginGravity(1f, 0f), Is.Null);
            Assert.That(board.GetTile(P(1, 2)), Is.EqualTo("tomato"));
            clear.Advance(0.25f);

            var gravity = swap.BeginGravity(1f, 0f);
            Assert.That(gravity.Falls.Count, Is.EqualTo(1));
            Assert.That(board.GetTile(P(1, 2)), Is.Null);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            Assert.That(swap.BeginGravity(1f, 0f), Is.SameAs(gravity));
            Assert.That(swap.InputLocked, Is.True);
            gravity.Advance(5f);
            Assert.That(gravity.IsAnimating, Is.False);
            Assert.That(swap.InputLocked, Is.True);
        }

        [Test]
        public void FourCellsTakeTwiceAsLongAsOneAtConstantAcceleration()
        {
            var board = MakeBoard(".T", "..", "..", "L.", "..");
            var gravity = new GravityPlayback(BoardResolver.ApplyGravity(board), 1f, 0f);
            Assert.That(gravity.HeightAboveTarget(1), Is.EqualTo(4f));
            gravity.Advance(0.5f);
            Assert.That(gravity.HeightAboveTarget(0), Is.EqualTo(0.75f));
            Assert.That(gravity.HeightAboveTarget(1), Is.EqualTo(3.75f));
            gravity.Advance(0.5f);
            Assert.That(gravity.HeightAboveTarget(0), Is.Zero);
            Assert.That(gravity.HeightAboveTarget(1), Is.EqualTo(3f));
            Assert.That(gravity.IsAnimating, Is.True);
            gravity.Advance(1f);
            Assert.That(gravity.HeightAboveTarget(1), Is.Zero);
            Assert.That(gravity.IsAnimating, Is.False);
        }

        [Test]
        public void AdjacentTilesBounceTogetherAndSettleExactlyEvenAfterLongFrame()
        {
            var gravity = new GravityPlayback(BoardResolver.ApplyGravity(MakeBoard("L", "T", ".")), 1f, 0.0625f);
            gravity.Advance(1f);
            Assert.That(gravity.HeightAboveTarget(0), Is.Zero);
            gravity.Advance(0.25f);
            Assert.That(gravity.HeightAboveTarget(0), Is.EqualTo(0.0625f));
            Assert.That(gravity.HeightAboveTarget(1), Is.EqualTo(gravity.HeightAboveTarget(0)));
            gravity.Advance(5f);
            Assert.That(gravity.HeightAboveTarget(0), Is.Zero);
            Assert.That(gravity.HeightAboveTarget(1), Is.Zero);
            Assert.That(gravity.IsAnimating, Is.False);
        }

        [Test]
        public void UnequalFallsInOneStackNeverOverlapDuringLanding()
        {
            var gravity = new GravityPlayback(BoardResolver.ApplyGravity(MakeBoard("T", ".", "L", ".")), 1f, 0.12f);
            for (int frame = 0; frame < 240; frame++)
            {
                gravity.Advance(0.01f);
                Assert.That(gravity.HeightAboveTarget(0), Is.InRange(0f, gravity.HeightAboveTarget(1)));
            }
            Assert.That(gravity.IsAnimating, Is.False);
        }

        [Test]
        public void ClearingOnlyTheTopRowDoesNotCreateAPhantomFall()
        {
            var swap = new SwapPlayback(MakeBoard("TLT", ".T."));
            swap.TryStart(P(1, 1), P(1, 0), 0.1f);
            swap.Advance(1f);
            swap.BeginClear(0.2f).Advance(1f);
            var gravity = swap.BeginGravity(0.15f, 0.08f);
            Assert.That(gravity.Falls, Is.Empty);
            Assert.That(gravity.IsAnimating, Is.False);
        }
    }
}
