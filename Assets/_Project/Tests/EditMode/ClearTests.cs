using System.Collections.Generic;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class ClearTests
    {
        [Test]
        public void ClearsOnlyMatchesAndLeavesFloatingTilesAndHolesInPlace()
        {
            var board = MakeBoard(".T.#", "LLLT");
            var result = BoardResolver.ClearMatches(board);

            Assert.That(result.Tiles.Count, Is.EqualTo(3));
            for (int x = 0; x < 3; x++)
            {
                Assert.That(board.GetTile(P(x, 0)), Is.Null);
                Assert.That(board.Definition.IsPlayable(P(x, 0)), Is.True);
            }
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(3, 0)), Is.EqualTo("tomato"));
            Assert.That(board.Definition.IsPlayable(P(3, 1)), Is.False);
            Assert.That(board.Definition.CreateState().GetTile(P(1, 0)), Is.EqualTo("lettuce"));
        }

        [Test]
        public void IntersectingRunsCollectTheirSharedTileOnlyOnce()
        {
            var board = MakeBoard("LLL", ".L.", ".L.");
            var result = BoardResolver.ClearMatches(board);

            var cells = new List<CellPosition>();
            foreach (var tile in result.Tiles)
            {
                cells.Add(tile.Position);
                Assert.That(board.GetTile(tile.Position), Is.Null);
                Assert.That(tile.IngredientId, Is.EqualTo("lettuce"));
            }
            Assert.That(cells, Is.EqualTo(new[] { P(1, 0), P(1, 1), P(0, 2), P(1, 2), P(2, 2) }));
            Assert.That(result.Collected["lettuce"], Is.EqualTo(5));
        }

        [Test]
        public void OneSwapClearsBothIngredientsInTheSameStep()
        {
            var board = MakeBoard("TLT", "LTL");
            Assert.That(SwapResolver.TrySwap(board, P(1, 0), P(1, 1)).Accepted, Is.True);
            var result = BoardResolver.ClearMatches(board);

            Assert.That(result.Tiles.Count, Is.EqualTo(6));
            Assert.That(result.Collected.Count, Is.EqualTo(2));
            Assert.That(result.Collected["lettuce"], Is.EqualTo(3));
            Assert.That(result.Collected["tomato"], Is.EqualTo(3));
            Assert.That(result.Tiles[0].IngredientId, Is.EqualTo("lettuce"));
            Assert.That(result.Tiles[3].IngredientId, Is.EqualTo("tomato"));
            Assert.That(MatchFinder.Find(board), Is.Empty);
        }

        [Test]
        public void DisconnectedRunsOfTheSameIngredientAreSummed()
        {
            var board = MakeBoard("TTTT#TTT");
            var result = BoardResolver.ClearMatches(board);
            Assert.That(result.Collected["tomato"], Is.EqualTo(7));
            Assert.That(result.Tiles.Count, Is.EqualTo(7));
        }

        [Test]
        public void NoMatchLeavesTheBoardUntouched()
        {
            var board = MakeBoard("LT#L", "TT.L");
            var result = BoardResolver.ClearMatches(board);
            Assert.That(result.Tiles, Is.Empty);
            Assert.That(result.Collected, Is.Empty);
            Assert.That(board.GetTile(P(0, 0)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(0, 1)), Is.EqualTo("lettuce"));
        }

        [Test]
        public void RepeatingClearDoesNotCollectTwiceOrAlterTheFirstReport()
        {
            var board = MakeBoard("LLL");
            var first = BoardResolver.ClearMatches(board);
            var second = BoardResolver.ClearMatches(board);
            Assert.That(second.Tiles, Is.Empty);
            Assert.That(second.Collected, Is.Empty);

            board.PlaceTile(P(0, 0), "tomato");
            Assert.That(first.Tiles[0].IngredientId, Is.EqualTo("lettuce"));
            Assert.That(first.Collected["lettuce"], Is.EqualTo(3));
        }
    }
}
