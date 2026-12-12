using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;
using NUnit.Framework;

namespace MatchKitchen.Tests
{
    public class BoardTests
    {
        private static readonly CellPosition Start = new CellPosition(0, 0);
        private static readonly CellPosition Hole = new CellPosition(1, 0);
        private static readonly CellPosition Empty = new CellPosition(2, 1);

        private static BoardDefinition Example() => new BoardDefinition(3, 2, new[] { Hole },
            new Dictionary<CellPosition, string> { [Start] = "lettuce" });

        [Test]
        public void ClearingLeavesAPlayableCellThatCanBeFilledAgain()
        {
            var board = Example().CreateState();
            Assert.That(board.RemoveTile(Start), Is.EqualTo("lettuce"));
            Assert.That(board.GetTile(Start), Is.Null);
            Assert.That(board.Definition.IsPlayable(Start), Is.True);
            Assert.That(board.RemoveTile(Start), Is.Null);
            board.PlaceTile(Start, "tomato");
            Assert.That(board.GetTile(Start), Is.EqualTo("tomato"));
        }

        [Test]
        public void ABlockedCellCannotReceiveATileButAnEmptyCellCan()
        {
            var board = Example().CreateState();
            Assert.That(board.Definition.IsPlayable(Hole), Is.False);
            Assert.Throws<InvalidOperationException>(() => board.PlaceTile(Hole, "tomato"));
            Assert.That(board.GetTile(Hole), Is.Null);
            board.PlaceTile(Empty, "lettuce");
            Assert.That(board.GetTile(new CellPosition(2, 1)), Is.EqualTo("lettuce"));
        }

        [Test]
        public void InvalidWritesNeverReplaceExistingTiles()
        {
            var board = Example().CreateState();
            Assert.Throws<InvalidOperationException>(() => board.PlaceTile(Start, "tomato"));
            Assert.Throws<ArgumentException>(() => board.PlaceTile(Empty, " "));
            Assert.That(board.GetTile(Start), Is.EqualTo("lettuce"));
            Assert.That(board.GetTile(Empty), Is.Null);
        }

        [Test]
        public void CoordinatesCannotWrapToAnotherRow()
        {
            var board = Example().CreateState();
            foreach (var outside in new[] { new CellPosition(-1, 1), new CellPosition(3, 0),
                         new CellPosition(0, -1), new CellPosition(0, 2) })
            {
                Assert.That(board.Definition.Contains(outside), Is.False);
                Assert.Throws<ArgumentOutOfRangeException>(() => board.GetTile(outside));
                Assert.Throws<ArgumentOutOfRangeException>(() => board.PlaceTile(outside, "tomato"));
                Assert.Throws<ArgumentOutOfRangeException>(() => board.RemoveTile(outside));
            }
        }

        [Test]
        public void DefinitionAndAttemptsAreIndependentOfInputAndEachOther()
        {
            var blocked = new[] { Hole };
            var tiles = new Dictionary<CellPosition, string> { [Start] = "lettuce" };
            var definition = new BoardDefinition(3, 2, blocked, tiles);
            blocked[0] = Start;
            tiles[Start] = "tomato";
            var first = definition.CreateState();
            var second = definition.CreateState();
            first.RemoveTile(Start);
            Assert.That(second.GetTile(Start), Is.EqualTo("lettuce"));
            Assert.That(definition.CreateState().GetTile(Start), Is.EqualTo("lettuce"));
            Assert.That(definition.IsPlayable(Hole), Is.False);
        }

        [Test]
        public void InvalidLayoutsFailBeforePlay()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BoardDefinition(0, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BoardDefinition(3, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BoardDefinition(1, 1, new[] { Hole }));
            Assert.Throws<ArgumentException>(() => new BoardDefinition(3, 2, new[] { Hole },
                new Dictionary<CellPosition, string> { [Hole] = "tomato" }));
            Assert.Throws<ArgumentException>(() => new BoardDefinition(3, 2, null,
                new Dictionary<CellPosition, string> { [Start] = " " }));
        }
    }
}
