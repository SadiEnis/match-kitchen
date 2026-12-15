using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class RefillPlaybackTests
    {
        private static IngredientPool Pool() => new IngredientPool(("lettuce", 1), ("tomato", 1));

        [Test]
        public void ThreeTilesEnterInOrderWithoutOvertaking()
        {
            var board = MakeBoard(".", ".", ".", "T");
            var spawns = BoardResolver.Refill(board, Pool(), new SeededRandomSource(42));
            var refill = new RefillPlayback(spawns, 1f, 0f);
            Assert.That(refill.HeightAboveTarget(0), Is.EqualTo(3f));
            Assert.That(refill.HasEntered(0), Is.False);

            refill.Advance(0.5f);
            Assert.That(refill.HasEntered(0), Is.True);
            Assert.That(refill.HasEntered(1), Is.False);
            refill.Advance(0.75f);
            Assert.That(refill.HasEntered(1), Is.True);
            Assert.That(refill.HasEntered(2), Is.False);
            for (int i = 1; i < 3; i++)
                Assert.That(refill.HeightAboveTarget(i), Is.EqualTo(refill.HeightAboveTarget(0)));

            refill.Advance(3f);
            Assert.That(refill.IsAnimating, Is.False);
            Assert.That(refill.HeightAboveTarget(2), Is.Zero);
            Assert.That(refill.HasEntered(2), Is.True);
        }

        [Test]
        public void BlockedCellsSplitQueuesAndSingleTileUsesTheGravityBounce()
        {
            var board = MakeBoard(".", "#", ".", ".");
            var spawns = BoardResolver.Refill(board, Pool(), new SeededRandomSource(42));
            var refill = new RefillPlayback(spawns, 1f, 0.0625f);
            refill.Advance(0.5f);
            Assert.That(refill.HasEntered(0), Is.True);
            Assert.That(refill.HasEntered(1), Is.False);
            Assert.That(refill.HasEntered(2), Is.True);
            Assert.That(refill.HeightAboveTarget(2), Is.EqualTo(0.75f));
            refill.Advance(0.75f);
            Assert.That(refill.HeightAboveTarget(2), Is.EqualTo(0.0625f));
            refill.Advance(1f);
            Assert.That(refill.IsAnimating, Is.False);
            Assert.That(board.GetTile(P(0, 2)), Is.Null);
        }

        [Test]
        public void RefillWaitsForLandingAndDrawsOnlyOnce()
        {
            var board = MakeBoard(".T.", "LTL", ".L.");
            var swap = new SwapPlayback(board);
            var random = new CountingRandom();
            Assert.That(swap.BeginRefill(Pool(), random, 1f, 0f), Is.Null);
            swap.TryStart(P(1, 0), P(1, 1), 0.2f);
            swap.Advance(1f);
            swap.BeginClear(0.2f).Advance(1f);
            var gravity = swap.BeginGravity(1f, 0.08f);
            gravity.Advance(1f);
            Assert.That(swap.BeginRefill(Pool(), random, 1f, 0f), Is.Null);
            Assert.That(random.Calls, Is.Zero);
            gravity.Advance(1f);

            var refill = swap.BeginRefill(Pool(), random, 1f, 0f);
            Assert.That(swap.BeginRefill(Pool(), random, 1f, 0f), Is.SameAs(refill));
            Assert.That(random.Calls, Is.EqualTo(7));
            Assert.That(swap.InputLocked, Is.True);
            Assert.That(BoardResolver.GetRefillStatus(board), Is.EqualTo(RefillStatus.Full));
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            Assert.That(swap.TryStart(P(1, 1), P(1, 0), 1f), Is.False);
        }

        [Test]
        public void TopRowClearRefillsEvenWhenNoExistingTileMoves()
        {
            var board = MakeBoard("TLT", "TTL");
            var swap = new SwapPlayback(board);
            swap.TryStart(P(1, 1), P(1, 0), 0.2f);
            swap.Advance(1f);
            swap.BeginClear(0.2f).Advance(1f);
            Assert.That(swap.BeginGravity(1f, 0f).Falls, Is.Empty);
            var refill = swap.BeginRefill(Pool(), new SeededRandomSource(42), 0.15f, 0.08f);
            Assert.That(refill.Spawns.Count, Is.EqualTo(3));
            refill.Advance(2f);
            Assert.That(refill.IsAnimating, Is.False);
            Assert.That(swap.InputLocked, Is.True);
        }

        [Test]
        public void FullBoardDoesNotAnimate()
        {
            var spawns = BoardResolver.Refill(MakeBoard("LT"), Pool(), new SeededRandomSource(42));
            Assert.That(new RefillPlayback(spawns, 1f, 0.1f).IsAnimating, Is.False);
        }

        private sealed class CountingRandom : IRandomSource
        {
            public int Calls { get; private set; }
            public int NextInt(int exclusiveMax)
            {
                Calls++;
                return 0;
            }
        }
    }
}
