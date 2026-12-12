using System;
using System.Collections.Generic;

namespace MatchKitchen.Core.Recipes
{
    public sealed class RecipeDefinition
    {
        public string Id { get; }
        public IReadOnlyList<IngredientRequirement> Ingredients { get; }

        public RecipeDefinition(string id, IEnumerable<IngredientRequirement> ingredients)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Recipe ID must not be empty.", nameof(id));
            if (ingredients == null) throw new ArgumentNullException(nameof(ingredients));

            var copy = new List<IngredientRequirement>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var ingredient in ingredients)
            {
                if (ingredient == null || !ids.Add(ingredient.IngredientId))
                    throw new ArgumentException("Ingredients must be non-null and unique.", nameof(ingredients));
                copy.Add(ingredient);
            }
            if (copy.Count == 0)
                throw new ArgumentException("A recipe needs at least one ingredient.", nameof(ingredients));

            Id = id;
            Ingredients = copy.AsReadOnly();
        }

        public RecipeProgress CreateProgress(int servings) => new RecipeProgress(this, servings);
    }
}
