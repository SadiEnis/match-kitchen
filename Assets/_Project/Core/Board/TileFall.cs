namespace MatchKitchen.Core.Board
{
    // One complete trip per moving tile, independent of animation timing.
    public readonly struct TileFall
    {
        public string IngredientId { get; }
        public CellPosition From { get; }
        public CellPosition To { get; }

        internal TileFall(string ingredientId, CellPosition from, CellPosition to)
        {
            IngredientId = ingredientId;
            From = from;
            To = to;
        }
    }
}
