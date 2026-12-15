using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Data;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class BoardView : MonoBehaviour
    {
        [Serializable]
        private sealed class TileArt
        {
            public IngredientAsset ingredient;
            public Sprite sprite;
        }

        [SerializeField] private SpriteRenderer frame;
        [SerializeField] private Sprite cellSprite;
        [SerializeField] private SpriteRenderer tilePrefab;
        [SerializeField] private TileArt[] tiles = Array.Empty<TileArt>();

        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private readonly List<(SpriteRenderer Cell, Color Original)> highlights = new List<(SpriteRenderer, Color)>();
        private SpriteRenderer[,] cells;
        private SpriteRenderer[,] pieces;

        public void Build(BoardState board)
        {
            foreach (var tile in tiles)
            {
                if (tile.ingredient == null || tile.sprite == null)
                    throw new InvalidOperationException("Each tile needs an ingredient and a sprite.");
                sprites.Add(tile.ingredient.Id, tile.sprite);
            }

            var layout = board.Definition;
            cells = new SpriteRenderer[layout.Width, layout.Height];
            pieces = new SpriteRenderer[layout.Width, layout.Height];
            frame.size = new Vector2(layout.Width + 0.5f, layout.Height + 0.5f);
            var origin = new Vector3((1 - layout.Width) * 0.5f, (1 - layout.Height) * 0.5f);
            for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new CellPosition(x, y);
                if (!layout.IsPlayable(cell)) continue;
                Vector3 point = origin + new Vector3(x, y);
                cells[x, y] = CreateCell(cell, point);
                var tile = Instantiate(tilePrefab, transform, false);
                pieces[x, y] = tile;
                RefreshTile(board, cell);
            }
        }

        public void Refresh(BoardState board)
        {
            ClearHighlights();
            for (int y = 0; y < board.Definition.Height; y++)
            for (int x = 0; x < board.Definition.Width; x++)
            {
                var cell = new CellPosition(x, y);
                if (board.Definition.IsPlayable(cell)) RefreshTile(board, cell);
            }
        }

        public void RaiseTile(CellPosition cell)
        {
            pieces[cell.X, cell.Y].sortingOrder = tilePrefab.sortingOrder + 1;
        }

        public void SetSwapOffset(CellPosition from, CellPosition to, Vector3 offset)
        {
            // Anchor to the stationary cells so rounding errors never accumulate.
            pieces[from.X, from.Y].transform.localPosition = cells[from.X, from.Y].transform.localPosition + offset;
            pieces[to.X, to.Y].transform.localPosition = cells[to.X, to.Y].transform.localPosition - offset;
        }

        public void FinishSwap(BoardState board, CellPosition from, CellPosition to, bool accepted)
        {
            if (accepted)
            {
                var moving = pieces[from.X, from.Y];
                pieces[from.X, from.Y] = pieces[to.X, to.Y];
                pieces[to.X, to.Y] = moving;
            }
            RefreshTile(board, from);
            RefreshTile(board, to);
        }

        public void SetClearScale(ClearResult result, float multiplier)
        {
            Vector3 scale = tilePrefab.transform.localScale * multiplier;
            for (int i = 0; i < result.Tiles.Count; i++)
            {
                var cell = result.Tiles[i].Position;
                pieces[cell.X, cell.Y].transform.localScale = scale;
            }
        }

        public void FinishClear(BoardState board, ClearResult result)
        {
            ClearHighlights();
            foreach (var tile in result.Tiles)
                RefreshTile(board, tile.Position);
        }

        private void RefreshTile(BoardState board, CellPosition cell)
        {
            string id = board.GetTile(cell);
            var tile = pieces[cell.X, cell.Y];
            Sprite sprite = null;
            if (id != null && !sprites.TryGetValue(id, out sprite))
                throw new InvalidOperationException($"No tile sprite for '{id}' at {cell}.");
            tile.transform.localPosition = cells[cell.X, cell.Y].transform.localPosition;
            tile.transform.localScale = tilePrefab.transform.localScale;
            tile.sortingOrder = tilePrefab.sortingOrder;
            tile.sprite = sprite;
            tile.name = $"{id ?? "Empty"} {cell}";
        }

        public void Highlight(CellPosition cell, Color color)
        {
            var background = cells[cell.X, cell.Y];
            highlights.Add((background, background.color));
            background.color = color;
        }

        public void ClearHighlights()
        {
            foreach (var highlight in highlights)
                highlight.Cell.color = highlight.Original;
            highlights.Clear();
        }

        private SpriteRenderer CreateCell(CellPosition cell, Vector3 point)
        {
            var background = new GameObject($"Cell {cell}").AddComponent<SpriteRenderer>();
            background.transform.SetParent(transform, false);
            background.transform.localPosition = point;
            background.sprite = cellSprite;
            background.sharedMaterial = frame.sharedMaterial;
            background.sortingOrder = frame.sortingOrder + 1;
            if ((cell.X + cell.Y) % 2 == 0)
                background.color = new Color32(239, 218, 192, 255);
            return background;
        }
    }
}
