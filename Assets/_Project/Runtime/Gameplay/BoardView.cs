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

        public void Build(BoardState board)
        {
            var sprites = new Dictionary<string, Sprite>();
            foreach (var tile in tiles)
            {
                if (tile.ingredient == null || tile.sprite == null)
                    throw new InvalidOperationException("Each tile needs an ingredient and a sprite.");
                sprites.Add(tile.ingredient.Id, tile.sprite);
            }

            var layout = board.Definition;
            frame.size = new Vector2(layout.Width + 0.5f, layout.Height + 0.5f);
            var origin = new Vector3((1 - layout.Width) * 0.5f, (1 - layout.Height) * 0.5f);
            for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new CellPosition(x, y);
                if (!layout.IsPlayable(cell)) continue;
                Vector3 point = origin + new Vector3(x, y);
                CreateCell(cell, point);

                string id = board.GetTile(cell);
                if (id == null) continue;
                if (!sprites.TryGetValue(id, out var sprite))
                    throw new InvalidOperationException($"No tile sprite for '{id}' at {cell}.");

                var tile = Instantiate(tilePrefab, transform, false);
                tile.name = $"{id} {cell}";
                tile.transform.localPosition = point;
                tile.sprite = sprite;
            }
        }

        private void CreateCell(CellPosition cell, Vector3 point)
        {
            var background = new GameObject($"Cell {cell}").AddComponent<SpriteRenderer>();
            background.transform.SetParent(transform, false);
            background.transform.localPosition = point;
            background.sprite = cellSprite;
            background.sharedMaterial = frame.sharedMaterial;
            background.sortingOrder = frame.sortingOrder + 1;
            if ((cell.X + cell.Y) % 2 == 0)
                background.color = new Color32(239, 218, 192, 255);
        }
    }
}
