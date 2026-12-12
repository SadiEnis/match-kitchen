using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;
using UnityEngine;

namespace MatchKitchen.Runtime.Data
{
    [CreateAssetMenu(menuName = "Match Kitchen/Board Layout", fileName = "BoardLayout")]
    public sealed class BoardLayoutAsset : ScriptableObject
    {
        [Serializable]
        private sealed class Row
        {
            public IngredientAsset[] cells = Array.Empty<IngredientAsset>();
        }

        [SerializeField, Tooltip("Top row first, cells from left to right. A missing ingredient leaves a playable cell empty.")]
        private Row[] rows = Array.Empty<Row>();

        public BoardDefinition ToDefinition()
        {
            int width = rows.Length == 0 ? 0 : rows[0]?.cells?.Length ?? 0;
            if (width == 0) throw new ArgumentException("A board layout needs at least one cell.");

            var tiles = new Dictionary<CellPosition, string>();
            for (int row = 0; row < rows.Length; row++)
            {
                var cells = rows[row]?.cells;
                if (cells == null || cells.Length != width)
                    throw new ArgumentException($"Row {row} must contain {width} cells.");

                // Inspector rows run down the screen. Core Y increases upwards.
                int y = rows.Length - 1 - row;
                for (int x = 0; x < width; x++)
                    if (cells[x] != null)
                        tiles.Add(new CellPosition(x, y), cells[x].Id);
            }
            return new BoardDefinition(width, rows.Length, startingTiles: tiles);
        }
    }
}
