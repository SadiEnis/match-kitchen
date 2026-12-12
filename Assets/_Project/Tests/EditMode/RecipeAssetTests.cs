using System;
using MatchKitchen.Runtime.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MatchKitchen.Tests
{
    public class RecipeAssetTests
    {
        private IngredientAsset lettuce;
        private IngredientAsset tomato;
        private RecipeAsset recipe;

        [SetUp]
        public void SetUp()
        {
            lettuce = MakeIngredient("lettuce");
            tomato = MakeIngredient("tomato");
            recipe = ScriptableObject.CreateInstance<RecipeAsset>();
            var serialized = new SerializedObject(recipe);
            serialized.FindProperty("id").stringValue = "salad";
            var entries = serialized.FindProperty("ingredients");
            entries.arraySize = 2;
            SetEntry(entries.GetArrayElementAtIndex(0), lettuce, 3);
            SetEntry(entries.GetArrayElementAtIndex(1), tomato, 2);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(recipe);
            UnityEngine.Object.DestroyImmediate(lettuce);
            UnityEngine.Object.DestroyImmediate(tomato);
        }

        [Test]
        public void InspectorDataCreatesIndependentProgressWithoutChangingAsset()
        {
            string before = EditorJsonUtility.ToJson(recipe);
            var first = recipe.ToDefinition().CreateProgress(2);
            first.Collect("lettuce", 6);
            first.Collect("tomato", 4);
            Assert.That(first.IsComplete, Is.True);
            Assert.That(recipe.ToDefinition().CreateProgress(2).Collected("lettuce"), Is.Zero);
            Assert.That(EditorJsonUtility.ToJson(recipe), Is.EqualTo(before));
        }

        [Test]
        public void InspectorEditsAffectNewDefinitionsButNotExistingSession()
        {
            var existing = recipe.ToDefinition().CreateProgress(1);
            var serialized = new SerializedObject(recipe);
            serialized.FindProperty("ingredients").GetArrayElementAtIndex(0).FindPropertyRelative("amount").intValue = 5;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.That(existing.Required("lettuce"), Is.EqualTo(3));
            Assert.That(recipe.ToDefinition().CreateProgress(1).Required("lettuce"), Is.EqualTo(5));
        }

        [Test]
        public void MissingIngredientAndInvalidAmountAreRejected()
        {
            var serialized = new SerializedObject(recipe);
            var entry = serialized.FindProperty("ingredients").GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("ingredient").objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.Throws<ArgumentException>(() => recipe.ToDefinition());
            entry.FindPropertyRelative("ingredient").objectReferenceValue = lettuce;
            entry.FindPropertyRelative("amount").intValue = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.Throws<ArgumentOutOfRangeException>(() => recipe.ToDefinition());
        }

        private static IngredientAsset MakeIngredient(string id)
        {
            var asset = ScriptableObject.CreateInstance<IngredientAsset>();
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("id").stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        private static void SetEntry(SerializedProperty entry, IngredientAsset ingredient, int amount)
        {
            entry.FindPropertyRelative("ingredient").objectReferenceValue = ingredient;
            entry.FindPropertyRelative("amount").intValue = amount;
        }
    }
}
