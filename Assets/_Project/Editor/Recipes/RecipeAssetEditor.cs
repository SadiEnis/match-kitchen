using System;
using MatchKitchen.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace MatchKitchen.Editor.Recipes
{
    [CustomEditor(typeof(RecipeAsset))]
    public sealed class RecipeAssetEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            try
            {
                var definition = ((RecipeAsset)target).ToDefinition();
                EditorGUILayout.LabelField("Bir porsiyon", EditorStyles.boldLabel);
                foreach (var ingredient in definition.Ingredients)
                    EditorGUILayout.LabelField(ingredient.IngredientId, ingredient.Amount.ToString());
                if (GUILayout.Button("Recipe Playground'da aç"))
                    RecipePlaygroundWindow.Open((RecipeAsset)target);
            }
            catch (ArgumentException error)
            {
                EditorGUILayout.HelpBox(error.Message, MessageType.Error);
            }
        }
    }
}
