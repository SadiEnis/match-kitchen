using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Runtime.Gameplay
{
    // Heights are in cells, time is in seconds.
    public sealed class GravityPlayback
    {
        private readonly FallMotion[] motions;
        private readonly float[] heights;
        private readonly float endTime;
        private float time;

        public IReadOnlyList<TileFall> Falls { get; }
        public bool IsAnimating => time < endTime;

        public GravityPlayback(IReadOnlyList<TileFall> falls, float oneCellSeconds, float bounceHeight)
        {
            Falls = falls;
            motions = new FallMotion[falls.Count];
            heights = new float[falls.Count];
            for (int i = 0; i < falls.Count; i++)
            {
                int distance = falls[i].From.Y - falls[i].To.Y;
                heights[i] = distance;
                motions[i] = new FallMotion(distance, oneCellSeconds, bounceHeight);
                endTime = Math.Max(endTime, motions[i].Duration);
            }
        }

        public float HeightAboveTarget(int index) => heights[index];

        public void Advance(float deltaSeconds)
        {
            if (!IsAnimating) return;
            time = Math.Min(endTime, time + Math.Max(0f, deltaSeconds));

            // Core emits each column bottom first. Sample from the top so the tile
            // above limits the rebound of the one below, even on unequal falls.
            for (int i = Falls.Count - 1; i >= 0; i--)
            {
                var fall = Falls[i];
                float height = motions[i].HeightAt(time);

                if (i + 1 < Falls.Count && Falls[i + 1].To.X == fall.To.X &&
                    Falls[i + 1].To.Y == fall.To.Y + 1)
                    height = Math.Min(height, heights[i + 1]);

                heights[i] = height;
            }
        }
    }
}
