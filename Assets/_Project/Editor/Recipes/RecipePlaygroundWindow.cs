using System;
using MatchKitchen.Core.Recipes;
using MatchKitchen.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace MatchKitchen.Editor.Recipes
{
    // Teaching/debug tool only. No state here is saved into an asset or included in builds.
    public sealed class RecipePlaygroundWindow : EditorWindow
    {
        [SerializeField] private RecipeAsset recipe;
        [SerializeField] private int servings = 1;
        private RecipeDefinition definition;
        private RecipeProgress progress;
        private string sessionLabel;
        private string message;
        private Vector2 scroll;

        [MenuItem("Match Kitchen/Recipe Playground")]
        public static void ShowWindow()
        {
            var selected = Selection.activeObject as RecipeAsset;
            Open(selected != null ? selected : AssetDatabase.LoadAssetAtPath<RecipeAsset>(
                "Assets/_Project/Content/Recipes/Salad.asset"));
        }

        public static void Open(RecipeAsset asset)
        {
            var window = GetWindow<RecipePlaygroundWindow>("Recipe Playground");
            window.minSize = new Vector2(360, 320);
            window.recipe = asset;
            window.StartSession();
            window.Show();
        }

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("Tarif tanımı → bağımsız deneme", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Play'e basmak gerekmez. Malzeme eklemek asset'i değiştirmez. Tarif veya porsiyon değişince Yeni deneme'ye bas.", MessageType.Info);
            recipe = (RecipeAsset)EditorGUILayout.ObjectField("Tarif", recipe, typeof(RecipeAsset), false);
            servings = EditorGUILayout.IntField("Porsiyon (yeni deneme)", servings);
            using (new EditorGUI.DisabledScope(recipe == null))
            {
                if (GUILayout.Button("Yeni deneme / sıfırla")) StartSession();
                if (GUILayout.Button("Tarifi Inspector'da seç")) Selection.activeObject = recipe;
            }

            if (progress != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(sessionLabel, EditorStyles.boldLabel);
                foreach (var ingredient in definition.Ingredients)
                {
                    string id = ingredient.IngredientId;
                    EditorGUILayout.LabelField(id, $"{progress.Collected(id)} / {progress.Required(id)}");
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button($"+1 {id}")) Collect(id, 1);
                        if (GUILayout.Button($"+3 {id}")) Collect(id, 3);
                    }
                }
                EditorGUILayout.HelpBox(progress.IsComplete ? "Tarif tamamlandı!" : "Malzemeler bekleniyor.",
                    progress.IsComplete ? MessageType.Info : MessageType.None);
            }
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, MessageType.Info);
            EditorGUILayout.EndScrollView();
        }

        private void StartSession()
        {
            definition = null;
            progress = null;
            message = null;
            if (recipe == null) return;
            try
            {
                var snapshot = recipe.ToDefinition();
                var newProgress = snapshot.CreateProgress(servings);
                definition = snapshot;
                progress = newProgress;
                sessionLabel = $"{recipe.DisplayName} × {servings} — aktif deneme";
            }
            catch (Exception error) when (error is ArgumentException || error is OverflowException)
            {
                message = "Deneme başlatılamadı: " + error.Message;
            }
        }

        private void Collect(string ingredientId, int amount)
        {
            int accepted = progress.Collect(ingredientId, amount);
            message = $"{amount} {ingredientId}: {accepted} kullanıldı, {amount - accepted} saklanmadı.";
        }
    }
}
