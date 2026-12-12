using System;

namespace MatchKitchen.Core.Recipes
{
    public sealed class IngredientRequirement
    {
        public string IngredientId { get; }
        public int Amount { get; }

        public IngredientRequirement(string ingredientId, int amount)
        {
            if (string.IsNullOrWhiteSpace(ingredientId))
                throw new ArgumentException("Ingredient ID must not be empty.", nameof(ingredientId));
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            IngredientId = ingredientId;
            Amount = amount;
        }
    }
}
