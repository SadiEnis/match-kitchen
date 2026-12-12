using System;
using System.Collections.Generic;

namespace MatchKitchen.Core.Board
{
    public sealed class IngredientPool
    {
        private readonly (string Id, int End)[] intervals;
        private readonly int total;

        public IngredientPool(params (string Id, int Weight)[] entries)
        {
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            if (entries.Length == 0) throw new ArgumentException("Empty ingredient pool.", nameof(entries));

            intervals = new (string, int)[entries.Length];
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (string.IsNullOrWhiteSpace(entry.Id) || !ids.Add(entry.Id))
                    throw new ArgumentException("Ingredient IDs must be non-empty and unique.", nameof(entries));
                if (entry.Weight <= 0)
                    throw new ArgumentOutOfRangeException(nameof(entries), "Weights must be positive.");

                total = checked(total + entry.Weight);
                intervals[i] = (entry.Id, total);
            }
        }

        public string Pick(IRandomSource random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));
            int ticket = random.NextInt(total);
            if (ticket < 0 || ticket >= total)
                throw new InvalidOperationException("Random source returned an out-of-range value.");

            // Pool order is part of the replay data. For weights 3:1, tickets 0..2 select the first ID.
            foreach (var interval in intervals)
                if (ticket < interval.End) return interval.Id;
            throw new InvalidOperationException("Invalid weight intervals.");
        }
    }
}
