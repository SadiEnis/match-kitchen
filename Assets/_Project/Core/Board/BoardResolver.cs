using System;
using System.Collections.Generic;
using MatchKitchen.Core.Matching;

namespace MatchKitchen.Core.Board
{
    public static class BoardResolver
    {
        public static ClearResult ClearMatches(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            // Finish both scans before removing anything. Intersections occur only once.
            var matches = MatchFinder.Find(board);
            if (matches.Count == 0) return ClearResult.Empty;

            var removed = new ClearedTile[matches.Count];
            for (int i = 0; i < matches.Count; i++)
            {
                var cell = matches[i];
                removed[i] = new ClearedTile(cell, board.RemoveTile(cell));
            }
            return new ClearResult(removed);
        }

        public static IReadOnlyList<TileFall> ApplyGravity(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            var layout = board.Definition;
            var falls = new List<TileFall>();
            for (int x = 0; x < layout.Width; x++)
            {
                // The next tile belongs at the lowest free row in this segment.
                int nextRow = 0;
                for (int y = 0; y < layout.Height; y++)
                {
                    var from = new CellPosition(x, y);
                    if (!layout.IsPlayable(from))
                    {
                        nextRow = y + 1;
                        continue;
                    }

                    string ingredient = board.GetTile(from);
                    if (ingredient == null) continue;

                    if (nextRow < y)
                    {
                        var to = new CellPosition(x, nextRow);
                        board.PlaceTile(to, ingredient);
                        board.RemoveTile(from);
                        falls.Add(new TileFall(ingredient, from, to));
                    }
                    nextRow++;
                }
            }
            return falls.AsReadOnly();
        }

        public static RefillStatus GetRefillStatus(BoardState board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            var layout = board.Definition;
            bool hasSpace = false;
            for (int x = 0; x < layout.Width; x++)
            {
                bool gapBelow = false;
                for (int y = 0; y < layout.Height; y++)
                {
                    var cell = new CellPosition(x, y);
                    if (!layout.IsPlayable(cell)) gapBelow = false;
                    else if (board.GetTile(cell) == null)
                    {
                        gapBelow = true;
                        hasSpace = true;
                    }
                    else if (gapBelow) return RefillStatus.NeedsGravity;
                }
            }
            return hasSpace ? RefillStatus.Ready : RefillStatus.Full;
        }

        public static IReadOnlyList<TileSpawn> Refill(BoardState board, IngredientPool pool, IRandomSource random)
        {
            if (pool == null) throw new ArgumentNullException(nameof(pool));
            if (random == null) throw new ArgumentNullException(nameof(random));
            // Validate the whole board before consuming any random draws.
            var status = GetRefillStatus(board);
            if (status == RefillStatus.NeedsGravity)
                throw new InvalidOperationException("Apply gravity before refilling.");
            if (status == RefillStatus.Full) return Array.Empty<TileSpawn>();

            var layout = board.Definition;
            var spawns = new List<TileSpawn>();
            for (int x = 0; x < layout.Width; x++)
            {
                for (int y = 0; y < layout.Height; y++)
                {
                    var cell = new CellPosition(x, y);
                    if (!layout.IsPlayable(cell) || board.GetTile(cell) != null) continue;

                    // On a settled board, every cell above this gap up to the next wall is empty.
                    int firstEmpty = y;
                    while (y + 1 < layout.Height && layout.IsPlayable(new CellPosition(x, y + 1))) y++;
                    var entry = new CellPosition(x, y);
                    for (int row = firstEmpty; row <= y; row++)
                        spawns.Add(new TileSpawn(pool.Pick(random), entry, row - firstEmpty, new CellPosition(x, row)));
                }
            }

            foreach (var spawn in spawns)
                board.PlaceTile(spawn.To, spawn.IngredientId);
            return spawns.AsReadOnly();
        }
    }
}
