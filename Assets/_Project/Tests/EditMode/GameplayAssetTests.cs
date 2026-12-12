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
