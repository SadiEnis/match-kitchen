using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class GravityTests
    {
        [Test]
        public void ClearThenGravityMovesOneTomatoThreeCellsWithoutRefilling()
        {
            var board = MakeBoard(".....", "..L..", ".LTL.", "..L..", "..L..");
            Assert.That(SwapResolver.TrySwap(board, P(2, 2), P(2, 3)).Accepted, Is.True);
            var clear = BoardResolver.ClearMatches(board);
            var falls = BoardResolver.ApplyGravity(board);

            Assert.That(falls.Count, Is.EqualTo(1));
            AssertFall(falls[0], "tomato", P(2, 3), P(2, 0));
            Assert.That(board.GetTile(P(2, 0)), Is.EqualTo("tomato"));
            for (int y = 1; y < 5; y++) Assert.That(board.GetTile(P(2, y)), Is.Null);
            Assert.That(clear.Collected["lettuce"], Is.EqualTo(5));
        }

        [Test]
        public void CompactionPreservesOrderWhenADestinationWasAnotherSource()
        {
            var board = MakeBoard("L", ".", "T", "L", ".");
            var falls = BoardResolver.ApplyGravity(board);

            Assert.That(falls.Count, Is.EqualTo(3));
            AssertFall(falls[0], "lettuce", P(0, 1), P(0, 0));
            AssertFall(falls[1], "tomato", P(0, 2), P(0, 1));
            AssertFall(falls[2], "lettuce", P(0, 4), P(0, 2));
            Assert.That(board.GetTile(P(0, 0)), Is.EqualTo("lettuce"));
            Assert.That(board.GetTile(P(0, 1)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(0, 2)), Is.EqualTo("lettuce"));
            Assert.That(board.GetTile(P(0, 3)), Is.Null);
            Assert.That(board.GetTile(P(0, 4)), Is.Null);
        }

        [Test]
        public void BlockedCellSplitsTheColumnAndColumnsResolveLeftToRight()
        {
            var board = MakeBoard("L.T..", "T....", "..#..", "..L..", ".....");
            var falls = BoardResolver.ApplyGravity(board);

            Assert.That(falls.Count, Is.EqualTo(4));
            AssertFall(falls[0], "tomato", P(0, 3), P(0, 0));
            AssertFall(falls[1], "lettuce", P(0, 4), P(0, 1));
            AssertFall(falls[2], "lettuce", P(2, 1), P(2, 0));
            AssertFall(falls[3], "tomato", P(2, 4), P(2, 3));
            Assert.That(board.GetTile(P(2, 1)), Is.Null);
            Assert.That(board.GetTile(P(2, 3)), Is.EqualTo("tomato"));
            Assert.That(board.Definition.IsPlayable(P(2, 2)), Is.False);
            Assert.That(board.GetTile(P(1, 0)), Is.Null);
        }

        [Test]
        public void SettledTilesNeverSlideDiagonallyOrGenerateMovements()
        {
            var board = MakeBoard(".T#.", ".##.", ".#L.", ".LT.");
            Assert.That(BoardResolver.ApplyGravity(board), Is.Empty);
            Assert.That(board.GetTile(P(1, 3)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(0, 0)), Is.Null);
            Assert.That(board.GetTile(P(3, 0)), Is.Null);
        }

        [Test]
        public void ASecondPassDoesNothingAndOldMovementRecordsSurviveLaterEdits()
        {
            var board = MakeBoard("LT", "..", "T.");
            var falls = BoardResolver.ApplyGravity(board);
            Assert.That(falls.Count, Is.EqualTo(2));
            Assert.That(BoardResolver.ApplyGravity(board), Is.Empty);
            board.RemoveTile(P(0, 1));
            AssertFall(falls[0], "lettuce", P(0, 2), P(0, 1));
            Assert.That(board.Definition.CreateState().GetTile(P(0, 2)), Is.EqualTo("lettuce"));
        }

        [Test]
        public void NewMatchRemainsAvailableForTheNextClearStep()
        {
            var board = MakeBoard("..T", ".T.", "T..");
            Assert.That(MatchFinder.Find(board), Is.Empty);
            var falls = BoardResolver.ApplyGravity(board);
            Assert.That(falls.Count, Is.EqualTo(2));
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[] { P(0, 0), P(1, 0), P(2, 0) }));
            Assert.That(BoardResolver.ClearMatches(board).Collected["tomato"], Is.EqualTo(3));
        }

        private static void AssertFall(TileFall fall, string id, CellPosition from, CellPosition to)
        {
            Assert.That(fall.IngredientId, Is.EqualTo(id));
            Assert.That(fall.From, Is.EqualTo(from));
            Assert.That(fall.To, Is.EqualTo(to));
        }
    }
}
