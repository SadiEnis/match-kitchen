using System;
using System.Collections.Generic;

namespace MatchKitchen.Core.Board
{
    // The shape and starting layout are shared, never the live tile array.
    public sealed class BoardDefinition
    {
        private readonly bool[,] blocked;
        private readonly string[,] initialTiles;

        public int Width { get; }
        public int Height { get; }

        public BoardDefinition(int width, int height,
            IEnumerable<CellPosition> blockedCells = null,
            IReadOnlyDictionary<CellPosition, string> startingTiles = null)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            Width = width;
            Height = height;
            blocked = new bool[width, height];
            initialTiles = new string[width, height];

            if (blockedCells != null)
            {
                foreach (var cell in blockedCells)
                {
                    CheckBounds(cell);
                    blocked[cell.X, cell.Y] = true;
                }
            }

            if (startingTiles == null) return;
            foreach (var pair in startingTiles)
            {
                if (!IsPlayable(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
                    throw new ArgumentException($"Invalid starting tile at {pair.Key}.", nameof(startingTiles));
                initialTiles[pair.Key.X, pair.Key.Y] = pair.Value;
            }
        }

        public bool Contains(CellPosition cell) =>
            cell.X >= 0 && cell.X < Width && cell.Y >= 0 && cell.Y < Height;

        public bool IsPlayable(CellPosition cell)
        {
            CheckBounds(cell);
            return !blocked[cell.X, cell.Y];
        }

        internal void CheckBounds(CellPosition cell)
        {
            if (!Contains(cell)) throw new ArgumentOutOfRangeException(nameof(cell), cell, "Outside board.");
        }

        public BoardState CreateState() => new BoardState(this, (string[,])initialTiles.Clone());
    }
}
