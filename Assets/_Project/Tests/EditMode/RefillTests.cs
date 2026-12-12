using System;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using NUnit.Framework;
using static MatchKitchen.Tests.TestBoard;

namespace MatchKitchen.Tests
{
    public class RefillTests
    {
        private static IngredientPool SaladPool() => new IngredientPool(("lettuce", 3), ("tomato", 1));

        [Test]
        public void FillsOnlyEmptyPlayableCellsInStableOrderWithIndependentEntries()
        {
            var board = MakeBoard("...", "TL.", "L#T", "T.L", "LLT");
            var random = new Draws(0, 3, 1, 3, 0);
            var spawns = BoardResolver.Refill(board, SaladPool(), random);

            Assert.That(spawns.Count, Is.EqualTo(5));
            AssertSpawn(spawns[0], "lettuce", P(0, 4), 0, P(0, 4));
            AssertSpawn(spawns[1], "tomato", P(1, 1), 0, P(1, 1));
            AssertSpawn(spawns[2], "lettuce", P(1, 4), 0, P(1, 4));
            AssertSpawn(spawns[3], "tomato", P(2, 4), 0, P(2, 3));
            AssertSpawn(spawns[4], "lettuce", P(2, 4), 1, P(2, 4));
            foreach (var spawn in spawns)
                Assert.That(board.GetTile(spawn.To), Is.EqualTo(spawn.IngredientId));
            Assert.That(board.GetTile(P(1, 2)), Is.Null);
            Assert.That(board.GetTile(P(0, 3)), Is.EqualTo("tomato"));
            Assert.That(board.GetTile(P(1, 0)), Is.EqualTo("lettuce"));
            Assert.That(BoardResolver.GetRefillStatus(board), Is.EqualTo(RefillStatus.Full));
            Assert.That(BoardResolver.Refill(board, SaladPool(), random), Is.Empty);
            Assert.That(random.Calls, Is.EqualTo(5));
        }

        [Test]
        public void FloatingTileRejectsWholeStepBeforeAnyDrawOrMutation()
        {
            var board = MakeBoard(".T", "..");
            var random = new Draws();
            Assert.That(BoardResolver.GetRefillStatus(board), Is.EqualTo(RefillStatus.NeedsGravity));
            Assert.Throws<InvalidOperationException>(() => BoardResolver.Refill(board, SaladPool(), random));
            Assert.That(random.Calls, Is.Zero);
            Assert.That(board.GetTile(P(0, 0)), Is.Null);
            Assert.That(board.GetTile(P(1, 1)), Is.EqualTo("tomato"));
            BoardResolver.ApplyGravity(board);
            Assert.That(BoardResolver.GetRefillStatus(board), Is.EqualTo(RefillStatus.Ready));
        }

        [Test]
        public void WeightsUseExactIntervalsAndSupportMoreThanTwoIngredients()
        {
            var pool = new IngredientPool(("lettuce", 2), ("tomato", 3), ("onion", 1));
            var random = new Draws(0, 1, 2, 4, 5);
            Assert.That(pool.Pick(random), Is.EqualTo("lettuce"));
            Assert.That(pool.Pick(random), Is.EqualTo("lettuce"));
            Assert.That(pool.Pick(random), Is.EqualTo("tomato"));
            Assert.That(pool.Pick(random), Is.EqualTo("tomato"));
            Assert.That(pool.Pick(random), Is.EqualTo("onion"));
            Assert.That(random.LastBound, Is.EqualTo(6));
        }

        [Test]
        public void RejectsInvalidPoolsBeforeUse()
        {
            Assert.Throws<ArgumentException>(() => new IngredientPool());
            Assert.Throws<ArgumentException>(() => new IngredientPool((" ", 2)));
            Assert.Throws<ArgumentException>(() => new IngredientPool(("a", 1), ("a", 2)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new IngredientPool(("a", 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new IngredientPool(("a", -1)));
            Assert.Throws<OverflowException>(() => new IngredientPool(("a", int.MaxValue), ("b", 1)));
        }

        [Test]
        public void SequenceIsStableAcrossTargetsIncludingSeedZero()
        {
            // SplitMix64 v1, seed 0. Changing this sequence invalidates replay data.
            var random = new SeededRandomSource(0);
            Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(0));
            foreach (int expected in new[] { 535, 700, 679, 444, 747 })
                Assert.That(random.NextInt(1000), Is.EqualTo(expected));
        }

        [Test]
        public void ReplayingASeedRestartsTheSequenceButSuccessiveRefillsAdvanceIt()
        {
            var board = MakeBoard("..");
            var pool = new IngredientPool(("lettuce", 1), ("tomato", 1));
            var random = new SeededRandomSource(42);
            var first = BoardResolver.Refill(board, pool, random);
            board.RemoveTile(P(0, 0));
            board.RemoveTile(P(1, 0));
            var next = BoardResolver.Refill(board, pool, random);
            var replay = BoardResolver.Refill(board.Definition.CreateState(), pool, new SeededRandomSource(42));
            Assert.That(first[0].IngredientId, Is.EqualTo("tomato"));
            Assert.That(first[1].IngredientId, Is.EqualTo("tomato"));
            Assert.That(next[0].IngredientId, Is.EqualTo("lettuce"));
            Assert.That(next[1].IngredientId, Is.EqualTo("lettuce"));
            Assert.That(replay, Is.EqualTo(first));
        }

        [Test]
        public void RefillMayCreateAMatchAndLeavesItForTheNextClear()
        {
            var board = MakeBoard("LL.");
            var spawns = BoardResolver.Refill(board, new IngredientPool(("lettuce", 1)), new Draws(0));
            Assert.That(spawns.Count, Is.EqualTo(1));
            Assert.That(MatchFinder.Find(board).Count, Is.EqualTo(3));
            Assert.That(BoardResolver.ClearMatches(board).Collected["lettuce"], Is.EqualTo(3));
            Assert.That(spawns[0].IngredientId, Is.EqualTo("lettuce"));
        }

        [Test]
        public void ClearAndGravityLeaveTheExistingTomatoUntouchedDuringRefill()
        {
            var board = MakeBoard("..T", "LLL", "...");
            BoardResolver.ClearMatches(board);
            BoardResolver.ApplyGravity(board);
            var spawns = BoardResolver.Refill(board, new IngredientPool(("lettuce", 1)), new SeededRandomSource(7));
            Assert.That(spawns.Count, Is.EqualTo(8));
            Assert.That(board.GetTile(P(2, 0)), Is.EqualTo("tomato"));
            Assert.That(board.Definition.CreateState().GetTile(P(2, 0)), Is.Null);
        }

        private static void AssertSpawn(TileSpawn spawn, string id, CellPosition entry, int index, CellPosition to)
        {
            Assert.That(spawn.IngredientId, Is.EqualTo(id));
            Assert.That(spawn.EntryCell, Is.EqualTo(entry));
            Assert.That(spawn.QueueIndex, Is.EqualTo(index));
            Assert.That(spawn.To, Is.EqualTo(to));
        }

        private sealed class Draws : IRandomSource
        {
            private readonly int[] values;
            public int Calls { get; private set; }
            public int LastBound { get; private set; }

            public Draws(params int[] values) => this.values = values;

            public int NextInt(int exclusiveMax)
            {
                LastBound = exclusiveMax;
                return values[Calls++];
            }
        }
    }
}
