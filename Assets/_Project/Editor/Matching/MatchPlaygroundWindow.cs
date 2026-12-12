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
        private static readonly string[] ClearViews = { "Temizleme öncesi", "Şimdiki tahta" };
        private static readonly string[] GravityViews = { "Düşüş öncesi", "Şimdiki tahta" };
        private static readonly string[] RefillViews = { "Dolum öncesi", "Şimdiki tahta" };
        private readonly HashSet<CellPosition> highlighted = new HashSet<CellPosition>();
        private readonly HashSet<CellPosition> beforeMatches = new HashSet<CellPosition>();
        private readonly Dictionary<CellPosition, string> previousTiles = new Dictionary<CellPosition, string>();
        private readonly Dictionary<CellPosition, TileFall> fallsByDestination = new Dictionary<CellPosition, TileFall>();
        private readonly Dictionary<CellPosition, TileSpawn> spawnsByDestination = new Dictionary<CellPosition, TileSpawn>();
        [SerializeField] private int seed = 42;
        [SerializeField] private int lettuceWeight = 1;
        [SerializeField] private int tomatoWeight = 1;
        private SeededRandomSource random;
        private Vector2 scroll;
        private string stepSummary;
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
            minSize = new Vector2(460, 590);
            LoadExample(".....", ".MMM.", "..M..", "..M..", ".....");
        }

        private void OnGUI()
        {
            using var view = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = view.scrollPosition;
            EditorGUILayout.LabelField("Tahta denemeleri", EditorStyles.boldLabel);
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
                if (GUILayout.Button("Yerçekimi")) LoadExample("M.D..", "D....", "..#..", "..M..", ".....");
                if (GUILayout.Button("Dolum örneği")) LoadExample(".M.M.", "MD.DM", "DM#MD", "MD.DM", "DMDMD");
            }

            if (previousTiles.Count > 0)
            {
                var views = spawnsByDestination.Count > 0 ? RefillViews :
                    fallsByDestination.Count > 0 ? GravityViews : ClearViews;
                bool preview = GUILayout.Toolbar(showBefore ? 0 : 1, views) == 0;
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
            EditorGUILayout.LabelField($"Eşleşen taş sayısı  •  {(showBefore ? beforeMatches.Count : highlighted.Count)}",
                EditorStyles.boldLabel);
            var refillStatus = BoardResolver.GetRefillStatus(board);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(showBefore || highlighted.Count == 0))
                    if (GUILayout.Button("Eşleşmeleri temizle", GUILayout.Height(26))) ClearMatches();
                using (new EditorGUI.DisabledScope(showBefore || highlighted.Count > 0 || refillStatus != RefillStatus.NeedsGravity))
                    if (GUILayout.Button("Yerçekimini uygula", GUILayout.Height(26))) ApplyGravity();
            }
            if (stepSummary != null) EditorGUILayout.LabelField(stepSummary, EditorStyles.boldLabel);
            if (swapMode) EditorGUILayout.LabelField($"Yapılan geçerli takas  •  {acceptedMoves}");

            if (showBefore)
                EditorGUILayout.HelpBox("Önizleme açık. Devam etmek için Şimdiki tahta'yı seç.", MessageType.Info);
            else if (swapMode)
                EditorGUILayout.HelpBox(feedback ?? "Takas bir üçlü oluşturursa tahtada kalır. Taşlar otomatik silinmez.", MessageType.Info);
            else
                EditorGUILayout.HelpBox("Fırça seçip hücreye tıkla. ✓ işaretli taşlar eşleşir. Kesişim bir kez sayılır.", MessageType.Info);

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(showBefore))
                DrawRefillControls(refillStatus);
        }

        private void DrawRefillControls(RefillStatus status)
        {
            EditorGUILayout.LabelField("Yeni taşlar", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Seed", GUILayout.Width(35));
                int nextSeed = EditorGUILayout.IntField(seed, GUILayout.MinWidth(60));
                if (nextSeed != seed)
                {
                    seed = nextSeed;
                    random = new SeededRandomSource(seed);
                }
                GUILayout.Label("Marul", GUILayout.Width(42));
                lettuceWeight = EditorGUILayout.IntField(lettuceWeight, GUILayout.MinWidth(45));
                GUILayout.Label("Domates", GUILayout.Width(60));
                tomatoWeight = EditorGUILayout.IntField(tomatoWeight, GUILayout.MinWidth(45));
            }

            long total = (long)lettuceWeight + tomatoWeight;
            bool valid = lettuceWeight > 0 && tomatoWeight > 0 && total <= int.MaxValue;
            if (!valid)
                EditorGUILayout.HelpBox("Pozitif tam sayı gir. Ağırlıkların toplamı 2.147.483.647’yi aşamaz.", MessageType.Warning);
            else
                EditorGUILayout.LabelField($"Marul %{100.0 * lettuceWeight / total:0.##}   •   Domates %{100.0 * tomatoWeight / total:0.##}");

            string label = status switch
            {
                RefillStatus.NeedsGravity when highlighted.Count > 0 => "Önce eşleşmeleri temizle",
                RefillStatus.NeedsGravity => "Önce yerçekimini uygula",
                RefillStatus.Full => "Tahta dolu",
                _ => "Boşlukları doldur"
            };
            using (new EditorGUI.DisabledScope(!valid || status != RefillStatus.Ready))
                if (GUILayout.Button(label, GUILayout.Height(26))) Refill();
            EditorGUILayout.LabelField("Örneği yeniden açmak seed dizisini başa alır.", EditorStyles.miniLabel);
        }

        private void Refill()
        {
            var pool = new IngredientPool(("lettuce", lettuceWeight), ("tomato", tomatoWeight));
            var spawns = BoardResolver.Refill(board, pool, random);
            selected = null;
            feedback = null;
            ResetComparison();
            beforeMatches.UnionWith(highlighted);
            highlighted.Clear();
            highlighted.UnionWith(MatchFinder.Find(board));
            foreach (var spawn in spawns)
            {
                spawnsByDestination.Add(spawn.To, spawn);
                previousTiles.Add(spawn.To, null);
            }
            stepSummary = $"{spawns.Count} yeni taş  •  Giriş sırasını görmek için taşın üzerine gel.";
            Repaint();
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
            ResetComparison();
            beforeMatches.UnionWith(highlighted);
            highlighted.Clear();
            foreach (var tile in result.Tiles)
                previousTiles.Add(tile.Position, tile.IngredientId);

            var totals = new List<string>();
            foreach (var pair in result.Collected)
                totals.Add($"{TileName(pair.Key)} × {pair.Value}");
            stepSummary = $"Son temizleme  •  {result.Tiles.Count} taş  •  {string.Join(" + ", totals)}";
            feedback = BoardResolver.GetRefillStatus(board) == RefillStatus.NeedsGravity
                ? "Boşlukları kapatmak için yerçekimini uygula."
                : "Taşlar yerleşti. Şimdi boşlukları doldurabilirsin.";
            Repaint();
        }

        private void ApplyGravity()
        {
            selected = null;
            feedback = null;
            var falls = BoardResolver.ApplyGravity(board);
            if (falls.Count == 0)
            {
                stepSummary = "Düşebilecek taş yok.";
                return;
            }

            RefreshMatches();
            // A destination may have been another tile's source. Restore sources last.
            foreach (var fall in falls)
            {
                fallsByDestination.Add(fall.To, fall);
                previousTiles[fall.To] = null;
            }
            foreach (var fall in falls)
                previousTiles[fall.From] = fall.IngredientId;

            stepSummary = $"{falls.Count} taş düştü  •  Hareketi görmek için taşın üzerine gel.";
        }

        // The preview overlays the old tiles. It never writes them back into the board.
        private void ResetComparison()
        {
            previousTiles.Clear();
            beforeMatches.Clear();
            fallsByDestination.Clear();
            spawnsByDestination.Clear();
            stepSummary = null;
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
            bool matched = (showBefore ? beforeMatches : highlighted).Contains(cell);
            string tile = board.GetTile(cell);
            if (showBefore && previousTiles.TryGetValue(cell, out string previousTile))
                tile = previousTile;
            bool hasFall = fallsByDestination.TryGetValue(cell, out var fall) && !showBefore;
            bool hasSpawn = spawnsByDestination.TryGetValue(cell, out var spawn) && !showBefore;
            string tooltip = hasFall ? $"{TileName(fall.IngredientId)}  {fall.From} → {fall.To}" : cell.ToString();
            if (hasSpawn)
                tooltip = $"{TileName(spawn.IngredientId)}  •  Giriş {spawn.EntryCell} → {spawn.To}  •  Sıra {spawn.QueueIndex + 1}";
            string label = playable ? TileName(tile) : "Kapalı";
            Color previous = GUI.backgroundColor;
            bool isSelected = selected.HasValue && selected.Value.Equals(cell);
            if (isSelected) GUI.backgroundColor = Color.cyan;
            else if (matched) GUI.backgroundColor = new Color(0.42f, 1f, 0.65f);
            else if (hasFall) GUI.backgroundColor = new Color(0.55f, 0.8f, 1f);
            else if (hasSpawn) GUI.backgroundColor = new Color(1f, 0.78f, 0.38f);

            using (new EditorGUI.DisabledScope(showBefore || !playable || (swapMode && tile == null)))
            {
                string marker = isSelected ? "▸ " : matched ? "✓ " : hasFall ? "↓ " : hasSpawn ? "+ " : "";
                var content = new GUIContent(marker + label, tooltip);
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
            random = new SeededRandomSource(seed);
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
