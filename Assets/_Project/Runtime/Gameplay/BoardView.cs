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
        private SpriteMask refillMask;
        private Sprite maskSprite;
        private MaterialPropertyBlock tileProperties;

#if UNITY_EDITOR
        internal string SpriteNameAt(CellPosition cell) =>
            pieces[cell.X, cell.Y].sprite?.name ?? "(boş)";
#endif

        public void Build(BoardState board)
        {
            foreach (var tile in tiles)
            {
                if (tile.ingredient == null || tile.sprite == null)
                    throw new InvalidOperationException("Each tile needs an ingredient and a sprite.");
                sprites.Add(tile.ingredient.Id, tile.sprite);
            }

            var layout = board.Definition;
            CreateRefillMask(layout);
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
            refillMask.enabled = false;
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
            if (accepted) ExchangePieces(from, to);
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

        public void SetFallPositions(GravityPlayback gravity)
        {
            for (int i = 0; i < gravity.Falls.Count; i++)
            {
                var fall = gravity.Falls[i];
                Vector3 target = cells[fall.To.X, fall.To.Y].transform.localPosition;
                pieces[fall.From.X, fall.From.Y].transform.localPosition =
                    target + Vector3.up * gravity.HeightAboveTarget(i);
            }
        }

        public void FinishGravity(BoardState board, IReadOnlyList<TileFall> falls)
        {
            // In bottom-up order every destination holds a vacant renderer.
            // A source can become the next destination in the same column.
            foreach (var fall in falls)
            {
                ExchangePieces(fall.From, fall.To);
                RefreshTile(board, fall.To);
                if (board.GetTile(fall.From) == null)
                    RefreshTile(board, fall.From);
            }
        }

        public void BeginRefill(BoardState board, RefillPlayback refill)
        {
            refillMask.enabled = true;
            foreach (var spawn in refill.Spawns)
            {
                // Gravity already put a vacant renderer at each destination.
                RefreshTile(board, spawn.To);
                pieces[spawn.To.X, spawn.To.Y].maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            SetSpawnPositions(refill);
        }

        public void SetSpawnPositions(RefillPlayback refill)
        {
            for (int i = 0; i < refill.Spawns.Count; i++)
            {
                var to = refill.Spawns[i].To;
                var tile = pieces[to.X, to.Y];
                tile.enabled = refill.HasEntered(i);
                tile.transform.localPosition = cells[to.X, to.Y].transform.localPosition
                    + Vector3.up * refill.HeightAboveTarget(i);
            }
        }

        public void FinishRefill(BoardState board, IReadOnlyList<TileSpawn> spawns)
        {
            foreach (var spawn in spawns)
                RefreshTile(board, spawn.To);
            refillMask.enabled = false;
        }

        private void ExchangePieces(CellPosition from, CellPosition to)
        {
            var moving = pieces[from.X, from.Y];
            pieces[from.X, from.Y] = pieces[to.X, to.Y];
            pieces[to.X, to.Y] = moving;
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
            tile.enabled = true;
            tile.maskInteraction = SpriteMaskInteraction.None;
            tile.sortingOrder = tilePrefab.sortingOrder;
            tile.sprite = sprite;
            // Reused masked sprites can draw a shared texture despite distinct sprite
            // references. Bind the texture per renderer, including after unmasking.
            if (sprite == null)
                tile.SetPropertyBlock(null);
            else
            {
                tileProperties ??= new MaterialPropertyBlock();
                tileProperties.SetTexture("_MainTex", sprite.texture);
                tile.SetPropertyBlock(tileProperties);
            }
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

        private void CreateRefillMask(BoardDefinition layout)
        {
            // One pixel per cell, aligned with the board's bottom-left origin.
            var texture = new Texture2D(layout.Width, layout.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
                texture.SetPixel(x, y, layout.IsPlayable(new CellPosition(x, y)) ? Color.white : Color.clear);
            texture.Apply(false);

            maskSprite = Sprite.Create(texture, new Rect(0, 0, layout.Width, layout.Height),
                new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect);
            refillMask = new GameObject("Refill Mask").AddComponent<SpriteMask>();
            refillMask.transform.SetParent(transform, false);
            refillMask.sprite = maskSprite;
            refillMask.alphaCutoff = 0.5f;
            refillMask.enabled = false;
        }

        private void OnDestroy()
        {
            if (maskSprite == null) return;
            Destroy(maskSprite.texture);
            Destroy(maskSprite);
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
