using System;
using MatchKitchen.Core.Recipes;
using UnityEngine;

namespace MatchKitchen.Runtime.Data
{
    [CreateAssetMenu(menuName = "Match Kitchen/Recipe", fileName = "Recipe")]
    public sealed class RecipeAsset : ScriptableObject
    {
        [Serializable]
        private sealed class IngredientEntry
        {
            [SerializeField] internal IngredientAsset ingredient;
            [SerializeField, Min(1)] internal int amount = 1;
        }

        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private IngredientEntry[] ingredients = Array.Empty<IngredientEntry>();

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;

        // Snapshot authoring data once. Existing sessions must not follow Inspector edits.
        public RecipeDefinition ToDefinition()
        {
            if (ingredients == null || ingredients.Length == 0)
                throw new ArgumentException("Recipe needs at least one ingredient.");

            var requirements = new IngredientRequirement[ingredients.Length];
            for (int i = 0; i < ingredients.Length; i++)
            {
                var entry = ingredients[i];
                if (entry == null || entry.ingredient == null)
                    throw new ArgumentException($"Ingredient at index {i} is missing.");
                requirements[i] = new IngredientRequirement(entry.ingredient.Id, entry.amount);
            }
            return new RecipeDefinition(id, requirements);
        }
    }
}
