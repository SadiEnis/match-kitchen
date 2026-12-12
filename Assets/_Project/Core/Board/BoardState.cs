using System;

namespace MatchKitchen.Core.Board
{
    public sealed class BoardState
    {
        // A tile is represented by the same ingredient ID used by recipes.
        // Null means no tile. The definition tells us if the cell can hold one.
        private readonly string[,] tiles;
        public BoardDefinition Definition { get; }

        internal BoardState(BoardDefinition definition, string[,] tiles)
        {
            Definition = definition;
            this.tiles = tiles;
        }

        public string GetTile(CellPosition cell)
        {
            Definition.CheckBounds(cell);
            return tiles[cell.X, cell.Y];
        }

        public void PlaceTile(CellPosition cell, string ingredientId)
        {
            if (!Definition.IsPlayable(cell))
                throw new InvalidOperationException($"Blocked cell at {cell}.");
            if (string.IsNullOrWhiteSpace(ingredientId))
                throw new ArgumentException("Ingredient ID must not be empty.", nameof(ingredientId));
            if (tiles[cell.X, cell.Y] != null)
                throw new InvalidOperationException($"Cell at {cell} already contains a tile.");

            tiles[cell.X, cell.Y] = ingredientId;
        }

        // Returning the removed ID lets the next step count collected ingredients.
        public string RemoveTile(CellPosition cell)
        {
            string removed = GetTile(cell);
            tiles[cell.X, cell.Y] = null;
            return removed;
        }
    }
}
