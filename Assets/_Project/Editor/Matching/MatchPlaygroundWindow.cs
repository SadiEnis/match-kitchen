using System.Collections.Generic;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using UnityEditor;
using UnityEngine;

namespace MatchKitchen.Editor.Matching
{
    public sealed class MatchPlaygroundWindow : EditorWindow
    {
        private static readonly string[] BrushNames = { "Marul", "Domates", "Sil" };
        private static readonly string[] BrushIds = { "lettuce", "tomato", null };
        private static readonly string[] Modes = { "Düzenle", "Takas" };
        private static readonly string[] Views = { "Temizleme öncesi", "Şimdiki tahta" };
        private readonly HashSet<CellPosition> highlighted = new HashSet<CellPosition>();
        private readonly Dictionary<CellPosition, string> clearedTiles = new Dictionary<CellPosition, string>();
        private string clearSummary;
        private bool showBefore;
        private BoardState board;
        private int brush;
        private bool swapMode;
        private CellPosition? selected;
        private string feedback;
        private int acceptedMoves;

        [MenuItem("Match Kitchen/Match Playground")]
        public static void ShowWindow() => GetWindow<MatchPlaygroundWindow>("Match Playground");

        private void OnEnable()
        {
            minSize = new Vector2(440, 590);
            LoadExample(".....", ".MMM.", "..M..", "..M..", ".....");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Eşleşme, takas ve temizleme", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("T şekli")) LoadExample(".....", ".MMM.", "..M..", "..M..", ".....");
                if (GUILayout.Button("Kesişim")) LoadExample("..D..", "..D..", "DDDDD", "..D..", "..D..");
                if (GUILayout.Button("Kesinti")) LoadExample(".....", "MM#MM", ".....", "DD.DD", ".....");
                if (GUILayout.Button("Boş tahta")) LoadExample(".....", ".....", ".....", ".....", ".....");
            }

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Takas örneği")) LoadSwapExample("..M..", "..#..", ".....");
                if (GUILayout.Button("Çift üçlü")) LoadSwapExample(".DMD.", "..#..", ".....");
                if (GUILayout.Button("T oluştur")) LoadSwapExample("..M..", "..M..", "..M..");
            }

            if (clearedTiles.Count > 0)
            {
                bool preview = GUILayout.Toolbar(showBefore ? 0 : 1, Views) == 0;
                if (preview != showBefore) selected = null;
                showBefore = preview;
            }

            using (new EditorGUI.DisabledScope(showBefore))
                DrawTools();

            EditorGUILayout.Space();
            for (int y = board.Definition.Height - 1; y >= 0; y--)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int x = 0; x < board.Definition.Width; x++)
                        DrawCell(new CellPosition(x, y));
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(showBefore
                ? $"Temizleme öncesi  •  {clearedTiles.Count} eşleşen taş"
                : $"Eşleşen taş sayısı  •  {highlighted.Count}", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(showBefore || highlighted.Count == 0))
                if (GUILayout.Button("Eşleşmeleri temizle", GUILayout.Height(26))) ClearMatches();
            if (clearSummary != null) EditorGUILayout.LabelField(clearSummary, EditorStyles.boldLabel);
            if (swapMode) EditorGUILayout.LabelField($"Yapılan geçerli takas  •  {acceptedMoves}");

            if (showBefore)
                EditorGUILayout.HelpBox("Önizleme açık. Devam etmek için Şimdiki tahta'yı seç.", MessageType.Info);
            else if (swapMode)
                EditorGUILayout.HelpBox(feedback ?? "Takas bir üçlü oluşturursa tahtada kalır. Taşlar otomatik silinmez.", MessageType.Info);
            else
                EditorGUILayout.HelpBox("Fırça seçip hücreye tıkla. ✓ işaretli taşlar eşleşir. Kesişim bir kez sayılır.", MessageType.Info);
        }

        private void DrawTools()
        {
            bool nextMode = GUILayout.Toolbar(swapMode ? 1 : 0, Modes) == 1;
            if (nextMode != swapMode)
            {
                swapMode = nextMode;
                selected = null;
                feedback = null;
            }
            if (swapMode)
                EditorGUILayout.LabelField("İki komşu taş seç. Seçimi kaldırmak için aynı taşa tıkla.");
            else
                brush = GUILayout.Toolbar(brush, BrushNames);
        }

        private void ClearMatches()
        {
            var result = BoardResolver.ClearMatches(board);
            selected = null;
            highlighted.Clear();
            ResetComparison();
            foreach (var tile in result.Tiles)
                clearedTiles.Add(tile.Position, tile.IngredientId);

            var totals = new List<string>();
            foreach (var pair in result.Collected)
                totals.Add($"{TileName(pair.Key)} × {pair.Value}");
            clearSummary = $"Son temizleme  •  {result.Tiles.Count} taş  •  {string.Join(" + ", totals)}";
            feedback = "Hücreler boş kaldı. Temizleme ek hamle harcamaz.";
            Repaint();
        }

        // The preview overlays the old tiles. It never writes them back into the board.
        private void ResetComparison()
        {
            clearedTiles.Clear();
            clearSummary = null;
            showBefore = false;
        }

        private static string TileName(string id) => id switch
        {
            "lettuce" => "Marul",
            "tomato" => "Domates",
            null => "·",
            _ => id
        };

        private void DrawCell(CellPosition cell)
        {
            bool playable = board.Definition.IsPlayable(cell);
            bool matched = highlighted.Contains(cell);
            string tile = board.GetTile(cell);
            if (showBefore && clearedTiles.TryGetValue(cell, out string removed))
            {
                tile = removed;
                matched = true;
            }
            string label = playable ? TileName(tile) : "Kapalı";
            Color previous = GUI.backgroundColor;
            bool isSelected = selected.HasValue && selected.Value.Equals(cell);
            if (isSelected) GUI.backgroundColor = Color.cyan;
            else if (matched) GUI.backgroundColor = new Color(0.42f, 1f, 0.65f);

            using (new EditorGUI.DisabledScope(showBefore || !playable || (swapMode && tile == null)))
            {
                var content = new GUIContent(isSelected ? "▸ " + label : matched ? "✓ " + label : label, cell.ToString());
                if (GUILayout.Button(content, GUILayout.Height(40)))
                {
                    if (swapMode) SelectForSwap(cell);
                    else
                    {
                        board.RemoveTile(cell);
                        if (BrushIds[brush] != null) board.PlaceTile(cell, BrushIds[brush]);
                        acceptedMoves = 0;
                        RefreshMatches();
                    }
                }
            }
            GUI.backgroundColor = previous;
        }

        private void LoadSwapExample(string upperRow, string lowerRow, string bottomRow)
        {
            LoadExample(".....", upperRow, ".MDM.", lowerRow, bottomRow);
            swapMode = true;
            feedback = "Ortadaki domatesi ve hemen üstündeki marulu seç.";
        }

        private void SelectForSwap(CellPosition cell)
        {
            if (!selected.HasValue)
            {
                selected = cell;
                feedback = $"{cell} seçildi. Şimdi bir komşusunu seç.";
                return;
            }

            var from = selected.Value;
            selected = null;
            if (from.Equals(cell))
            {
                feedback = "Seçim kaldırıldı.";
                return;
            }

            var result = SwapResolver.TrySwap(board, from, cell);
            if (result.Accepted)
            {
                ResetComparison();
                acceptedMoves++;
                highlighted.Clear();
                highlighted.UnionWith(result.Matches);
                feedback = $"{from} ↔ {cell} geçerli. Eşleşen taşlar inceleyebilmen için tahtada kaldı.";
            }
            else
            {
                feedback = result.Failure switch
                {
                    SwapFailure.NotAdjacent => "Yalnızca yatay veya dikey komşular yer değiştirebilir.",
                    SwapFailure.SameIngredient => "İki taş aynı malzemeyi taşıyor. Farklı taşlar seç.",
                    SwapFailure.NoMatch => $"{from} ↔ {cell} eşleşme oluşturmadı. Takas geri alındı.",
                    _ => "Taş bulunan iki açık hücre seç."
                };
            }
            Repaint();
        }

        // Example data is local to this editor window. Rows run top to bottom.
        private void LoadExample(params string[] rows)
        {
            selected = null;
            feedback = null;
            acceptedMoves = 0;
            swapMode = false;
            var holes = new List<CellPosition>();
            var tiles = new Dictionary<CellPosition, string>();
            for (int row = 0; row < rows.Length; row++)
            for (int x = 0; x < rows[row].Length; x++)
            {
                var cell = new CellPosition(x, rows.Length - 1 - row);
                switch (rows[row][x])
                {
                    case '#': holes.Add(cell); break;
                    case 'M': tiles.Add(cell, "lettuce"); break;
                    case 'D': tiles.Add(cell, "tomato"); break;
                }
            }
            board = new BoardDefinition(rows[0].Length, rows.Length, holes, tiles).CreateState();
            RefreshMatches();
        }

        private void RefreshMatches()
        {
            ResetComparison();
            highlighted.Clear();
            highlighted.UnionWith(MatchFinder.Find(board));
            Repaint();
        }
    }
}
