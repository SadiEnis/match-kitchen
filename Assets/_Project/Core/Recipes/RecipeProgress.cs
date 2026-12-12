using System;
using System.Collections.Generic;

namespace MatchKitchen.Core.Recipes
{
    public sealed class RecipeProgress
    {
        private readonly Dictionary<string, int> required = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> collected = new Dictionary<string, int>(StringComparer.Ordinal);

        internal RecipeProgress(RecipeDefinition recipe, int servings)
        {
            if (servings <= 0) throw new ArgumentOutOfRangeException(nameof(servings));
            foreach (var ingredient in recipe.Ingredients)
            {
                required.Add(ingredient.IngredientId, checked(ingredient.Amount * servings));
                collected.Add(ingredient.IngredientId, 0);
            }
        }

        public bool IsComplete
        {
            get
            {
                foreach (var pair in required)
                    if (collected[pair.Key] < pair.Value) return false;
                return true;
            }
        }

        public int Required(string ingredientId) => required.TryGetValue(ingredientId, out var amount) ? amount : 0;
        public int Collected(string ingredientId) => collected.TryGetValue(ingredientId, out var amount) ? amount : 0;

        // Returns only the accepted amount. The caller can route the remainder elsewhere.
        public int Collect(string ingredientId, int amount)
        {
            if (string.IsNullOrWhiteSpace(ingredientId))
                throw new ArgumentException("Ingredient ID must not be empty.", nameof(ingredientId));
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (!required.TryGetValue(ingredientId, out var target)) return 0;
            int accepted = Math.Min(amount, target - collected[ingredientId]);
            collected[ingredientId] += accepted;
            return accepted;
        }
    }
}
