using System.Collections.Generic;
using MatchKitchen.Core.Board;
using UnityEditor;
using UnityEngine;

namespace MatchKitchen.Editor.Board
{
    public sealed class BoardPlaygroundWindow : EditorWindow
    {
        private BoardState board;
        private CellPosition selected;

        [MenuItem("Match Kitchen/Board Playground")]
        public static void ShowWindow() => GetWindow<BoardPlaygroundWindow>("Board Playground");

        private void OnEnable()
        {
            minSize = new Vector2(410, 350);
            var layout = new BoardDefinition(5, 4,
                new[] { new CellPosition(2, 1), new CellPosition(2, 2) },
                new Dictionary<CellPosition, string>
                {
                    [new CellPosition(0, 0)] = "lettuce",
                    [new CellPosition(1, 0)] = "tomato",
                    [new CellPosition(4, 3)] = "lettuce"
                });
            board = layout.CreateState();
            selected = new CellPosition(0, 0);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Tahta denemesi", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Bir hücre seç. Sol alt köşe (0, 0).");
            var layout = board.Definition;
            for (int y = layout.Height - 1; y >= 0; y--)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int x = 0; x < layout.Width; x++)
                    {
                        var cell = new CellPosition(x, y);
                        var color = GUI.backgroundColor;
                        if (selected.Equals(cell)) GUI.backgroundColor = Color.cyan;
                        else if (!layout.IsPlayable(cell)) GUI.backgroundColor = Color.gray;
                        if (GUILayout.Button(Label(cell), GUILayout.Height(38))) selected = cell;
                        GUI.backgroundColor = color;
                    }
                }
            }

            EditorGUILayout.Space();
            bool playable = layout.IsPlayable(selected);
            bool occupied = board.GetTile(selected) != null;
            EditorGUILayout.LabelField($"Seçili hücre {selected}  •  {Label(selected)}", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(!occupied))
                    if (GUILayout.Button("Taşı kaldır")) board.RemoveTile(selected);

                using (new EditorGUI.DisabledScope(!playable || occupied))
                {
                    if (GUILayout.Button("Marul koy")) board.PlaceTile(selected, "lettuce");
                    if (GUILayout.Button("Domates koy")) board.PlaceTile(selected, "tomato");
                }
            }

            if (GUILayout.Button("Başlangıç düzenine dön")) board = layout.CreateState();
            EditorGUILayout.HelpBox(playable
                ? "Taşı kaldırınca hücre boş kalır. Buraya başka bir taş koyabilirsin."
                : "Kapalı hücreye taş konamaz.", MessageType.Info);
        }

        private string Label(CellPosition cell)
        {
            if (!board.Definition.IsPlayable(cell)) return "Kapalı";
            return board.GetTile(cell) switch
            {
                "lettuce" => "Marul",
                "tomato" => "Domates",
                null => "Boş",
                var id => id
            };
        }
    }
}
