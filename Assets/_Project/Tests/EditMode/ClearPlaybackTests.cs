using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Gameplay;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class ClearPlaybackTests
    {
        [Test]
        public void OnlyCompletedAcceptedSwapCanStartClear()
        {
            var board = MakeBoard("TLT", ".T.");
            var swap = new SwapPlayback(board);
            Assert.That(swap.BeginClear(1f), Is.Null);
            swap.TryStart(P(0, 1), P(1, 1), 0.2f);
            swap.Advance(1f);
            Assert.That(swap.BeginClear(1f), Is.Null);
            Assert.That(swap.InputLocked, Is.False);

            swap.TryStart(P(1, 1), P(1, 0), 0.2f);
            Assert.That(swap.BeginClear(1f), Is.Null);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            swap.Advance(0.2f);
            var clear = swap.BeginClear(1f);
            Assert.That(clear.Result.Collected["tomato"], Is.EqualTo(3));
            Assert.That(board.GetTile(P(1, 1)), Is.Null);
            Assert.That(board.GetTile(P(1, 0)), Is.EqualTo("lettuce"));
            Assert.That(swap.InputLocked, Is.True);
            Assert.That(swap.BeginClear(1f), Is.SameAs(clear));
        }

        [Test]
        public void BothRowsShareOnePulseAndStopAtZero()
        {
            var swap = new SwapPlayback(MakeBoard("TLT", "LTL"));
            swap.TryStart(P(1, 1), P(1, 0), 0.2f);
            swap.Advance(0.2f);
            var clear = swap.BeginClear(1f);
            Assert.That(clear.Result.Tiles.Count, Is.EqualTo(6));
            Assert.That(clear.Scale, Is.EqualTo(1f));
            clear.Advance(0.3f);
            Assert.That(clear.Scale, Is.GreaterThan(1f));
            clear.Advance(0.4f);
            Assert.That(clear.Scale, Is.InRange(0.01f, 0.99f));
            clear.Advance(2f);
            Assert.That(clear.IsAnimating, Is.False);
            Assert.That(clear.Scale, Is.Zero);
            Assert.That(swap.InputLocked, Is.True);
        }

        [Test]
        public void PlaybackDoesNotClearOrCountAnIntersectionAgain()
        {
            var board = MakeBoard("LLL", ".L.", ".L.");
            var clear = new ClearPlayback(BoardResolver.ClearMatches(board), 0f);
            board.PlaceTile(P(1, 2), "tomato");
            clear.Advance(1f);
            clear.Advance(1f);
            Assert.That(clear.Scale, Is.Zero);
            Assert.That(clear.Result.Tiles.Count, Is.EqualTo(5));
            Assert.That(clear.Result.Collected["lettuce"], Is.EqualTo(5));
            Assert.That(board.GetTile(P(1, 2)), Is.EqualTo("tomato"));
        }
    }
}
