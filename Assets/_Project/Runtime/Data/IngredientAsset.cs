using UnityEngine;

namespace MatchKitchen.Runtime.Data
{
    [CreateAssetMenu(menuName = "Match Kitchen/Ingredient", fileName = "Ingredient")]
    public sealed class IngredientAsset : ScriptableObject
    {
        [SerializeField, Tooltip("Stable ID, e.g. lettuce. Do not change after content references it.")]
        private string id;
        [SerializeField] private string displayName;

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
    }
}
