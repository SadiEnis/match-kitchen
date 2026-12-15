using System;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Runtime.Gameplay
{
    // One shared clock keeps every tile in the same clear step in sync.
    public sealed class ClearPlayback
    {
        private const float PeakTime = 0.30f;
        private const float PeakScale = 1.16f;
        private readonly float duration;
        private float elapsed;

        public ClearResult Result { get; }
        public bool IsAnimating => elapsed < duration;

        public ClearPlayback(ClearResult result, float seconds)
        {
            Result = result;
            duration = result.Tiles.Count == 0 ? 0f : Math.Max(0.01f, seconds);
        }

        public void Advance(float deltaSeconds)
        {
            elapsed = Math.Min(duration, elapsed + Math.Max(0f, deltaSeconds));
        }

        public float Scale
        {
            get
            {
                if (!IsAnimating) return 0f;
                float t = elapsed / duration;
                if (t < PeakTime)
                    return 1f + (PeakScale - 1f) * Smooth(t / PeakTime);
                return PeakScale * (1f - Smooth((t - PeakTime) / (1f - PeakTime)));
            }
        }

        private static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
