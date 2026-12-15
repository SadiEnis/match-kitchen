using MatchKitchen.Core.Board;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class SwapAnimator : MonoBehaviour
    {
        [SerializeField, Min(0.01f), Tooltip("Duration of one leg. A rejected swap takes two legs.")]
        private float secondsPerLeg = 0.16f;

        [SerializeField, Min(0.01f), Tooltip("Seconds for the matched tiles to grow and disappear together.")]
        private float clearDuration = 0.24f;

        [Header("Gravity")]
        [SerializeField, Min(0.01f), Tooltip("Time to fall one cell before the bounce.")]
        private float oneCellSeconds = 0.15f;

        [SerializeField, Range(0f, 0.15f), Tooltip("Maximum rebound in cell units. Zero disables the bounce.")]
        private float bounceHeight = 0.08f;

        private static readonly Color Rejected = new Color32(255, 112, 111, 255);
        private static readonly Color Matched = new Color32(92, 232, 185, 255);

        private BoardState board;
        private BoardView view;
        private SwapPlayback playback;
        private IngredientPool pool;
        private IRandomSource random;

        public bool InputLocked => !isActiveAndEnabled || playback == null || playback.InputLocked;

#if UNITY_EDITOR
        internal RefillPlayback LastRefill => playback?.Refill;
#endif

        public void Initialize(BoardState state, BoardView boardView, IngredientPool pool, IRandomSource random)
        {
            board = state;
            view = boardView;
            this.pool = pool;
            this.random = random;
            playback = new SwapPlayback(state);
        }

        public void TrySwap(CellPosition from, CellPosition to)
        {
            if (InputLocked || !playback.TryStart(from, to, secondsPerLeg)) return;
            view.RaiseTile(from);
        }

        private void Update()
        {
            if (playback == null) return;
            if (playback.IsAnimating)
                UpdateSwap();
            else if (playback.Clear?.IsAnimating == true)
                UpdateClear(playback.Clear);
            else if (playback.Gravity?.IsAnimating == true)
                UpdateGravity(playback.Gravity);
            else if (playback.Refill?.IsAnimating == true)
                UpdateRefill(playback.Refill);
        }

        private void UpdateSwap()
        {
            bool wasReturning = playback.Returning;
            playback.Advance(Time.deltaTime);
            var from = playback.From;
            var to = playback.To;
            if (playback.IsAnimating)
            {
                view.SetSwapOffset(from, to, playback.Offset);
                if (!wasReturning && playback.Returning)
                {
                    view.Highlight(from, Rejected);
                    view.Highlight(to, Rejected);
                }
                return;
            }

            view.FinishSwap(board, from, to, playback.Result.Accepted);
            view.ClearHighlights();
            var clear = playback.BeginClear(clearDuration);
            if (clear == null) return;
            foreach (var tile in clear.Result.Tiles)
            {
                view.Highlight(tile.Position, Matched);
                view.RaiseTile(tile.Position);
            }
        }

        private void UpdateClear(ClearPlayback clear)
        {
            clear.Advance(Time.deltaTime);
            if (clear.IsAnimating)
                view.SetClearScale(clear.Result, clear.Scale);
            else
            {
                // Hide the cleared sprites before the model compacts the columns.
                view.FinishClear(board, clear.Result);
                var gravity = playback.BeginGravity(oneCellSeconds, bounceHeight);
                // A top-row clear leaves gaps but no existing tiles to animate.
                if (!gravity.IsAnimating) BeginRefill();
            }
        }

        private void UpdateGravity(GravityPlayback gravity)
        {
            gravity.Advance(Time.deltaTime);
            if (gravity.IsAnimating)
                view.SetFallPositions(gravity);
            else
            {
                view.FinishGravity(board, gravity.Falls);
                BeginRefill();
            }
        }

        private void BeginRefill()
        {
            var refill = playback.BeginRefill(pool, random, oneCellSeconds, bounceHeight);
            if (refill.IsAnimating) view.BeginRefill(board, refill);
        }

        private void UpdateRefill(RefillPlayback refill)
        {
            refill.Advance(Time.deltaTime);
            if (refill.IsAnimating)
                view.SetSpawnPositions(refill);
            else
                view.FinishRefill(board, refill.Spawns);
        }
    }
}
