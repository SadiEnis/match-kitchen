namespace MatchKitchen.Core.Board
{
    public interface IRandomSource
    {
        // Returns an integer in [0, exclusiveMax).
        int NextInt(int exclusiveMax);
    }
}
