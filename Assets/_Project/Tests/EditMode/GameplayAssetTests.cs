using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using MatchKitchen.Runtime.Data;
using NUnit.Framework;
using UnityEditor;

namespace MatchKitchen.Tests
{
    public class GameplayAssetTests
    {
        [Test]
        public void PrototypeRefillsSecondColumnFromItsConfiguredPool()
        {
            var asset = AssetDatabase.LoadAssetAtPath<BoardLayoutAsset>(
                "Assets/_Project/Content/Boards/Prototype01.asset");
            var board = asset.ToDefinition().CreateState();
            var swap = SwapResolver.TrySwap(board, new CellPosition(0, 0), new CellPosition(1, 0));
            Assert.That(swap.Accepted, Is.True);
            BoardResolver.ClearMatches(board);
            BoardResolver.ApplyGravity(board);
            var spawns = BoardResolver.Refill(board, asset.ToIngredientPool(), new SeededRandomSource(42));
            Assert.That(spawns.Count, Is.EqualTo(3));
            for (int i = 0; i < spawns.Count; i++)
            {
                Assert.That(spawns[i].To, Is.EqualTo(new CellPosition(1, 5 + i)));
                Assert.That(spawns[i].EntryCell, Is.EqualTo(new CellPosition(1, 7)));
            }
            Assert.That(BoardResolver.GetRefillStatus(board), Is.EqualTo(RefillStatus.Full));
        }

        [Test]
        public void PrototypeStartsFullWithoutMatchesAndHasAKnownMove()
        {
            var asset = AssetDatabase.LoadAssetAtPath<BoardLayoutAsset>(
                "Assets/_Project/Content/Boards/Prototype01.asset");
            Assert.That(asset, Is.Not.Null);
            var board = asset.ToDefinition().CreateState();
            Assert.That(board.Definition.Width, Is.EqualTo(8));
            Assert.That(board.Definition.Height, Is.EqualTo(8));
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                Assert.That(board.GetTile(new CellPosition(x, y)), Is.Not.Null);

            Assert.That(MatchFinder.Find(board), Is.Empty);
            var swap = SwapResolver.TrySwap(board, new CellPosition(1, 7), new CellPosition(1, 6));
            Assert.That(swap.Accepted, Is.True);
            Assert.That(board.GetTile(new CellPosition(1, 7)), Is.EqualTo("tomato"));
        }
    }
}
