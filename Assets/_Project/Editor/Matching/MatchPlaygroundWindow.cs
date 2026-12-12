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
        private readonly HashSet<CellPosition> highlighted = new HashSet<CellPosition>();
        private BoardState board;
        private int brush;

        [MenuItem("Match Kitchen/Match Playground")]
        public static void ShowWindow() => GetWindow<MatchPlaygroundWindow>("Match Playground");

        private void OnEnable()
        {
            minSize = new Vector2(390, 415);
            LoadExample(".....", ".MMM.", "..M..", "..M..", ".....");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Eşleşmeleri bul", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("T şekli")) LoadExample(".....", ".MMM.", "..M..", "..M..", ".....");
                if (GUILayout.Button("Kesişim")) LoadExample("..D..", "..D..", "DDDDD", "..D..", "..D..");
                if (GUILayout.Button("Kesinti")) LoadExample(".....", "MM#MM", ".....", "DD.DD", ".....");
                if (GUILayout.Button("Boş tahta")) LoadExample(".....", ".....", ".....", ".....", ".....");
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Fırça seçip hücreye tıkla.");
            brush = GUILayout.Toolbar(brush, BrushNames);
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
            EditorGUILayout.LabelField($"Eşleşen taş sayısı  •  {highlighted.Count}", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("✓ işaretli taşlar yatay veya dikey en az üçlü bir diziye ait. " +
                "Kesişimdeki taş bir kez sayılır. Bu önizlemede taşlar otomatik silinmez.", MessageType.Info);
        }

        private void DrawCell(CellPosition cell)
        {
            bool playable = board.Definition.IsPlayable(cell);
            bool matched = highlighted.Contains(cell);
            string tile = board.GetTile(cell);
            string label = !playable ? "Kapalı" : tile == "lettuce" ? "Marul" : tile == "tomato" ? "Domates" : "·";
            Color previous = GUI.backgroundColor;
            if (matched) GUI.backgroundColor = new Color(0.42f, 1f, 0.65f);

            using (new EditorGUI.DisabledScope(!playable))
            {
                var content = new GUIContent(matched ? "✓ " + label : label, cell.ToString());
                if (GUILayout.Button(content, GUILayout.Height(40)))
                {
                    board.RemoveTile(cell);
                    if (BrushIds[brush] != null) board.PlaceTile(cell, BrushIds[brush]);
                    RefreshMatches();
                }
            }
            GUI.backgroundColor = previous;
        }

        // Example data is local to this editor window. Rows run top to bottom.
        private void LoadExample(params string[] rows)
        {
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
            highlighted.Clear();
            highlighted.UnionWith(MatchFinder.Find(board));
            Repaint();
        }
    }
}
