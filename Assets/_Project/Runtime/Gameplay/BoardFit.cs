using System;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    public static class BoardFit
    {
        // Keep 3% on each side of the limiting dimension.
        private const float Fill = 0.94f;

        public static Rect Inside(Rect available, float width, float height)
        {
            float scale = Fill * Math.Min(available.width / width, available.height / height);
            var size = new Vector2(width, height) * scale;
            return new Rect(available.center - size * 0.5f, size);
        }
    }
}
