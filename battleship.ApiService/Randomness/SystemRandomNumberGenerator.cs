namespace battleship.ApiService.Randomness;

public class SystemRandomNumberGenerator : IRandomNumberGenerator
{
    private readonly Random _random;

    public SystemRandomNumberGenerator() => _random = Random.Shared;

    public SystemRandomNumberGenerator(int seed) => _random = new Random(seed);

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}
