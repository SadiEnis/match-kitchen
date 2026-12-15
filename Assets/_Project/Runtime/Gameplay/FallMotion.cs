using System;

namespace MatchKitchen.Runtime.Gameplay
{
    // Both existing and newly spawned pieces follow the same free fall and rebound.
    internal readonly struct FallMotion
    {
        private readonly int distance;
        private readonly float secondsPerUnit;
        private readonly float landingTime;
        private readonly float bounceTime;

        public float Duration => (landingTime + bounceTime) * secondsPerUnit;

        public FallMotion(int distance, float oneCellSeconds, float bounceHeight)
        {
            this.distance = distance;
            secondsPerUnit = Math.Max(0.01f, oneCellSeconds);
            landingTime = (float)Math.Sqrt(distance);
            bounceTime = 2f * (float)Math.Sqrt(Math.Max(0f, bounceHeight));
        }

        public float HeightAt(float seconds)
        {
            if (seconds >= Duration) return 0f;
            float time = seconds / secondsPerUnit;
            float sinceLanding = time - landingTime;
            float height = sinceLanding < 0f
                ? distance - time * time
                : sinceLanding * (bounceTime - sinceLanding);
            return Math.Max(0f, height);
        }
    }
}
