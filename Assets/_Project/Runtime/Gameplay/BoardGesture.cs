using System;
using MatchKitchen.Core.Board;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    // Points are relative to the board center. One local unit is one cell.
    public sealed class BoardGesture
    {
        private const float SwipeThreshold = 0.35f;
        private readonly BoardState board;
        private CellPosition? pressed;
        private Vector2 start;

        public CellPosition? Selected { get; private set; }
        public CellPosition? Highlighted => pressed ?? Selected;

        public BoardGesture(BoardState board)
        {
            this.board = board;
        }

        public void Press(Vector2 point)
        {
            start = point;
            var layout = board.Definition;
            var cell = new CellPosition(
                (int)Math.Floor(point.x + layout.Width * 0.5f),
                (int)Math.Floor(point.y + layout.Height * 0.5f));

            if (HasTile(cell)) pressed = cell;
            else Cancel();
        }

        public (CellPosition From, CellPosition To)? Release(Vector2 point)
        {
            if (!pressed.HasValue) return null;
            var origin = pressed.Value;
            pressed = null;
            Vector2 delta = point - start;
            float dx = Math.Abs(delta.x);
            float dy = Math.Abs(delta.y);

            if (Math.Max(dx, dy) >= SwipeThreshold)
            {
                Selected = null;
                // Ignore ambiguous diagonals. A long gesture still moves one cell.
                if (Math.Min(dx, dy) >= 0.8f * Math.Max(dx, dy)) return null;
                var target = dx > dy
                    ? new CellPosition(origin.X + Math.Sign(delta.x), origin.Y)
                    : new CellPosition(origin.X, origin.Y + Math.Sign(delta.y));
                if (HasTile(target)) return (origin, target);
                return null;
            }

            if (Selected.HasValue)
            {
                var previous = Selected.Value;
                Selected = null;
                if (previous.Equals(origin)) return null;
                if (Math.Abs(previous.X - origin.X) + Math.Abs(previous.Y - origin.Y) == 1)
                    return (previous, origin);
            }

            Selected = origin;
            return null;
        }

        public void Cancel()
        {
            pressed = null;
            Selected = null;
        }

        private bool HasTile(CellPosition cell) =>
            board.Definition.Contains(cell) && board.GetTile(cell) != null;
    }
}
