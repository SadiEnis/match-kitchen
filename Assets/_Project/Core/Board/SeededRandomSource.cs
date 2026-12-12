using System;

namespace MatchKitchen.Core.Board
{
    // One stream per attempt. Keep the algorithm and draw order stable for replays.
    public sealed class SeededRandomSource : IRandomSource
    {
        public const string Algorithm = "splitmix64-v1";
        private ulong state;

        public SeededRandomSource(int seed) => state = unchecked((uint)seed);

        public int NextInt(int exclusiveMax)
        {
            if (exclusiveMax <= 0) throw new ArgumentOutOfRangeException(nameof(exclusiveMax));
            ulong bound = (ulong)exclusiveMax;
            // Discard the incomplete interval so every ticket is equally likely.
            ulong threshold = unchecked(0UL - bound) % bound;
            ulong value;
            do { value = NextUInt64(); } while (value < threshold);
            return (int)(value % bound);
        }

        private ulong NextUInt64()
        {
            unchecked
            {
                ulong z = state += 0x9E3779B97F4A7C15UL;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
