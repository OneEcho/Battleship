namespace battleship.ApiService.Randomness;

public interface IRandomNumberGenerator
{
    int Next(int minInclusive, int maxExclusive);
}
