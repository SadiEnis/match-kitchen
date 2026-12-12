using System;
using NUnit.Framework;
using MatchKitchen.Core.Recipes;

namespace MatchKitchen.Tests
{
    public class RecipeTests
    {
        private static RecipeDefinition Salad() => new RecipeDefinition("salad", new[]
        {
            new IngredientRequirement("lettuce", 3),
            new IngredientRequirement("tomato", 2)
        });

        [Test]
        public void TwoServingsAcceptAllLettuceBeforeTomatoes()
        {
            var progress = Salad().CreateProgress(2);
            Assert.That(progress.Required("lettuce"), Is.EqualTo(6));
            Assert.That(progress.Required("tomato"), Is.EqualTo(4));
            Assert.That(progress.Collect("lettuce", 6), Is.EqualTo(6));
            Assert.That(progress.IsComplete, Is.False);
            progress.Collect("tomato", 4);
            Assert.That(progress.IsComplete, Is.True);
        }

        [Test]
        public void ExcessAndUnneededIngredientsAreNotStored()
        {
            var progress = Salad().CreateProgress(1);
            Assert.That(progress.Collect("lettuce", 8), Is.EqualTo(3));
            Assert.That(progress.Collect("lettuce", 1), Is.Zero);
            Assert.That(progress.Collect("onion", 5), Is.Zero);
            Assert.That(progress.Collected("lettuce"), Is.EqualTo(3));
            Assert.That(progress.Collected("onion"), Is.Zero);
        }

        [Test]
        public void SessionsAndDefinitionDoNotShareProgress()
        {
            var recipe = Salad();
            var first = recipe.CreateProgress(1);
            var second = recipe.CreateProgress(1);
            first.Collect("lettuce", 3);
            Assert.That(second.Collected("lettuce"), Is.Zero);
            Assert.That(recipe.Ingredients[0].Amount, Is.EqualTo(3));
        }

        [Test]
        public void DefinitionCopiesItsInput()
        {
            var input = new[] { new IngredientRequirement("lettuce", 3) };
            var recipe = new RecipeDefinition("salad", input);
            input[0] = new IngredientRequirement("lettuce", 99);
            Assert.That(recipe.CreateProgress(1).Required("lettuce"), Is.EqualTo(3));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void InvalidIngredientAmountsAreRejected(int amount)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new IngredientRequirement("lettuce", amount));
        }

        [Test]
        public void InvalidDefinitionsAreRejected()
        {
            Assert.Throws<ArgumentException>(() => new IngredientRequirement(" ", 1));
            Assert.Throws<ArgumentException>(() => new RecipeDefinition(" ", new[] { new IngredientRequirement("lettuce", 1) }));
            Assert.Throws<ArgumentException>(() => new RecipeDefinition("salad", Array.Empty<IngredientRequirement>()));
            Assert.Throws<ArgumentException>(() => new RecipeDefinition("salad", new[]
            {
                new IngredientRequirement("lettuce", 1), new IngredientRequirement("lettuce", 2)
            }));
        }

        [Test]
        public void InvalidCollectionAndServingCountsAreRejected()
        {
            var recipe = Salad();
            Assert.Throws<ArgumentOutOfRangeException>(() => recipe.CreateProgress(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => recipe.CreateProgress(-1));
            Assert.Throws<OverflowException>(() => recipe.CreateProgress(int.MaxValue));
            var progress = recipe.CreateProgress(1);
            Assert.Throws<ArgumentOutOfRangeException>(() => progress.Collect("lettuce", -1));
            Assert.That(progress.Collect("lettuce", 0), Is.Zero);
        }
    }
}
