using System;
using System.Collections.Generic;
using MatchKitchen.Core.Board;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class RefillPlayback
    {
        private readonly FallMotion[] motions;
        private readonly float duration;
        private float elapsed;

        public IReadOnlyList<TileSpawn> Spawns { get; }
        public bool IsAnimating => elapsed < duration;

        public RefillPlayback(IReadOnlyList<TileSpawn> spawns, float oneCellSeconds, float bounceHeight)
        {
            Spawns = spawns;
            motions = new FallMotion[spawns.Count];
            for (int i = 0; i < spawns.Count; i++)
            {
                var spawn = spawns[i];
                // Each queue starts one cell above its own segment, one tile apart.
                int startRow = spawn.EntryCell.Y + 1 + spawn.QueueIndex;
                motions[i] = new FallMotion(startRow - spawn.To.Y, oneCellSeconds, bounceHeight);
                duration = Math.Max(duration, motions[i].Duration);
            }
        }

        public float HeightAboveTarget(int index) => motions[index].HeightAt(elapsed);

        public bool HasEntered(int index)
        {
            var spawn = Spawns[index];
            // Keep waiting tiles hidden even when a second segment exists above.
            return HeightAboveTarget(index) < spawn.EntryCell.Y + 1 - spawn.To.Y;
        }

        public void Advance(float deltaSeconds)
        {
            elapsed = Math.Min(duration, elapsed + Math.Max(0f, deltaSeconds));
        }
    }
}
