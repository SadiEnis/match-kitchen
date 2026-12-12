using System.Collections.Generic;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using NUnit.Framework;

namespace MatchKitchen.Tests
{
    public class MatchFinderTests
    {
        [Test]
        public void HorizontalTripleAtRightEdgeStopsAtDifferentIngredient()
        {
            var board = MakeBoard("TTLLL");
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[] { P(2, 0), P(3, 0), P(4, 0) }));
        }

        [Test]
        public void VerticalRunIncludesEveryTileUpToTopEdge()
        {
            var board = MakeBoard(".T", ".T", ".T", ".T", ".T", ".L");
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[]
                { P(1, 1), P(1, 2), P(1, 3), P(1, 4), P(1, 5) }));
        }

        [Test]
        public void PairsAndDiagonalTriplesAreNotMatches()
        {
            Assert.That(MatchFinder.Find(MakeBoard("LL.", ".LL", "..L")), Is.Empty);
        }

        [Test]
        public void EmptyAndBlockedCellsBreakRuns()
        {
            Assert.That(MatchFinder.Find(MakeBoard("LL.LL", "TT#TT", ".....")), Is.Empty);
            Assert.That(MatchFinder.Find(MakeBoard("LT", "LT", ".#", "LT")), Is.Empty);
        }

        [Test]
        public void TShapeCountsTheIntersectionOnce()
        {
            var board = MakeBoard("LLL", ".L.", ".L.");
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[]
                { P(0, 2), P(1, 2), P(2, 2), P(1, 1), P(1, 0) }));
        }

        [Test]
        public void CrossingRunsDoNotHideTheRestOfEitherLine()
        {
            var board = MakeBoard(".T.", "TTT", ".T.");
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[]
                { P(1, 0), P(1, 1), P(1, 2), P(0, 1), P(2, 1) }));
        }

        [Test]
        public void SimultaneousRunsWithDifferentIngredientsStaySeparate()
        {
            var board = MakeBoard("LLLTTTT", "TTLL...");
            Assert.That(MatchFinder.Find(board), Is.EquivalentTo(new[]
                { P(0, 1), P(1, 1), P(2, 1), P(3, 1), P(4, 1), P(5, 1), P(6, 1) }));
        }

        [Test]
        public void FindingDoesNotClearTilesOrReuseThePreviousResult()
        {
            var board = MakeBoard("LLL");
            var first = MatchFinder.Find(board);
            Assert.That(MatchFinder.Find(board), Is.EqualTo(first));
            Assert.That(board.RemoveTile(P(1, 0)), Is.EqualTo("lettuce"));
            Assert.That(MatchFinder.Find(board), Is.Empty);
            Assert.That(first.Count, Is.EqualTo(3));
        }

        private static CellPosition P(int x, int y) => new CellPosition(x, y);

        // Rows are written top to bottom, just as they appear in the window.
        private static BoardState MakeBoard(params string[] rows)
        {
            var holes = new List<CellPosition>();
            var tiles = new Dictionary<CellPosition, string>();
            for (int row = 0; row < rows.Length; row++)
            for (int x = 0; x < rows[row].Length; x++)
            {
                var position = P(x, rows.Length - 1 - row);
                switch (rows[row][x])
                {
                    case '#': holes.Add(position); break;
                    case 'L': tiles.Add(position, "lettuce"); break;
                    case 'T': tiles.Add(position, "tomato"); break;
                    case '.': break;
                    default: throw new System.ArgumentException("Unknown test tile.");
                }
            }
            return new BoardDefinition(rows[0].Length, rows.Length, holes, tiles).CreateState();
        }
    }
}
