namespace MatchKitchen.Core.Board
{
    public enum RefillStatus { Full, NeedsGravity, Ready }

    public readonly struct TileSpawn
    {
        public string IngredientId { get; }
        public CellPosition To { get; }

        // Uppermost playable cell in this segment. The animation enters from its top edge.
        public CellPosition EntryCell { get; }

        // Zero enters first and falls furthest. No off-board coordinates are written to BoardState.
        public int QueueIndex { get; }

        internal TileSpawn(string ingredientId, CellPosition entryCell, int queueIndex, CellPosition to)
        {
            IngredientId = ingredientId;
            EntryCell = entryCell;
            QueueIndex = queueIndex;
            To = to;
        }
    }
}
