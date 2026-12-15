using System;
using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    // Each leg uses board-local units. The second tile follows the opposite offset.
    public sealed class SwapPlayback
    {
        private const float ArcHeight = 0.18f;
        private readonly BoardState board;
        private float legSeconds;
        private float elapsed;

        public CellPosition From { get; private set; }
        public CellPosition To { get; private set; }
        public SwapResult Result { get; private set; }
        public bool IsAnimating { get; private set; }
        public bool Returning => IsAnimating && !Result.Accepted && elapsed >= legSeconds;

        public ClearPlayback Clear { get; private set; }
        public GravityPlayback Gravity { get; private set; }
        public RefillPlayback Refill { get; private set; }

        // The preview stops after refill until cascades are connected.
        public bool InputLocked => IsAnimating || Result?.Accepted == true;

        public SwapPlayback(BoardState board)
        {
            this.board = board;
        }

        public bool TryStart(CellPosition from, CellPosition to, float secondsPerLeg)
        {
            if (InputLocked) return false;

            var result = SwapResolver.TrySwap(board, from, to);
            if (!result.Accepted && result.Failure != SwapFailure.NoMatch &&
                result.Failure != SwapFailure.SameIngredient) return false;

            From = from;
            To = to;
            Result = result;
            elapsed = 0f;
            legSeconds = Math.Max(0.01f, secondsPerLeg);
            IsAnimating = true;
            return true;
        }

        // Called after the view has placed the swapped tiles at their destinations.
        public ClearPlayback BeginClear(float seconds)
        {
            if (IsAnimating || Result?.Accepted != true) return null;
            return Clear ??= new ClearPlayback(BoardResolver.ClearMatches(board), seconds);
        }

        public GravityPlayback BeginGravity(float oneCellSeconds, float bounceHeight)
        {
            if (Clear == null || Clear.IsAnimating) return null;
            return Gravity ??= new GravityPlayback(BoardResolver.ApplyGravity(board), oneCellSeconds, bounceHeight);
        }

        public RefillPlayback BeginRefill(IngredientPool pool, IRandomSource random, float oneCellSeconds, float bounceHeight)
        {
            if (Gravity == null || Gravity.IsAnimating) return null;
            return Refill ??= new RefillPlayback(BoardResolver.Refill(board, pool, random), oneCellSeconds, bounceHeight);
        }

        public void Advance(float deltaSeconds)
        {
            if (!IsAnimating) return;
            float duration = Result.Accepted ? legSeconds : 2f * legSeconds;
            elapsed = Math.Min(duration, elapsed + Math.Max(0f, deltaSeconds));
            IsAnimating = elapsed < duration;
        }

        public Vector3 Offset
        {
            get
            {
                if (Result == null) return Vector3.zero;
                var direction = new Vector3(To.X - From.X, To.Y - From.Y);
                if (!IsAnimating) return Result.Accepted ? direction : Vector3.zero;

                float t = elapsed / legSeconds;
                if (Returning) t = 2f - t;
                float progress = t * t * (3f - 2f * t);
                float lift = 4f * ArcHeight * progress * (1f - progress);
                return direction * progress + new Vector3(-direction.y, direction.x) * lift;
            }
        }
    }
}
