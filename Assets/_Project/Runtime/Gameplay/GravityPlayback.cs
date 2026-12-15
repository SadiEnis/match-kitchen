using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Runtime.Gameplay
{
    // Heights are in cells. One time unit is the free fall through one cell.
    public sealed class GravityPlayback
    {
        private readonly float secondsPerUnit;
        private readonly float bounceTime;
        private readonly float[] landingTimes;
        private readonly float[] heights;
        private readonly float endTime;
        private float time;

        public IReadOnlyList<TileFall> Falls { get; }
        public bool IsAnimating => time < endTime;

        public GravityPlayback(IReadOnlyList<TileFall> falls, float oneCellSeconds, float bounceHeight)
        {
            Falls = falls;
            secondsPerUnit = Math.Max(0.01f, oneCellSeconds);
            bounceTime = 2f * (float)Math.Sqrt(Math.Max(0f, bounceHeight));
            landingTimes = new float[falls.Count];
            heights = new float[falls.Count];
            for (int i = 0; i < falls.Count; i++)
            {
                heights[i] = falls[i].From.Y - falls[i].To.Y;
                landingTimes[i] = (float)Math.Sqrt(heights[i]);
                endTime = Math.Max(endTime, landingTimes[i] + bounceTime);
            }
        }

        public float HeightAboveTarget(int index) => heights[index];

        public void Advance(float deltaSeconds)
        {
            if (!IsAnimating) return;
            time = Math.Min(endTime, time + Math.Max(0f, deltaSeconds) / secondsPerUnit);

            // Core emits each column bottom first. Sample from the top so the tile
            // above limits the rebound of the one below, even on unequal falls.
            for (int i = Falls.Count - 1; i >= 0; i--)
            {
                var fall = Falls[i];
                float sinceLanding = time - landingTimes[i];
                float height = sinceLanding < 0f
                    ? fall.From.Y - fall.To.Y - time * time
                    : sinceLanding * (bounceTime - sinceLanding);

                if (i + 1 < Falls.Count && Falls[i + 1].To.X == fall.To.X &&
                    Falls[i + 1].To.Y == fall.To.Y + 1)
                    height = Math.Min(height, heights[i + 1]);

                heights[i] = time >= landingTimes[i] + bounceTime ? 0f : Math.Max(0f, height);
            }
        }
    }
}
