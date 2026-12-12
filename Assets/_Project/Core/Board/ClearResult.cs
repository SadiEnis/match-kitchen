using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MatchKitchen.Core.Board
{
    public readonly struct ClearedTile
    {
        public CellPosition Position { get; }
        public string IngredientId { get; }

        internal ClearedTile(CellPosition position, string ingredientId)
        {
            Position = position;
            IngredientId = ingredientId;
        }
    }

    // A single step's snapshot, independent of later changes to the board.
    public sealed class ClearResult
    {
        internal static readonly ClearResult Empty = new ClearResult(Array.Empty<ClearedTile>());

        public IReadOnlyList<ClearedTile> Tiles { get; }
        public IReadOnlyDictionary<string, int> Collected { get; }

        internal ClearResult(ClearedTile[] removed)
        {
            Tiles = Array.AsReadOnly(removed);
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var tile in removed)
            {
                counts.TryGetValue(tile.IngredientId, out int previous);
                counts[tile.IngredientId] = previous + 1;
            }
            Collected = new ReadOnlyDictionary<string, int>(counts);
        }
    }
}
