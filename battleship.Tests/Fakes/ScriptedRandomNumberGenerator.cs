using battleship.ApiService.Randomness;

namespace battleship.Tests.Fakes;

// Returns a fixed, pre-scripted sequence of values instead of real randomness,
// so tests can force exact ship placement and assert deterministic outcomes.
public class ScriptedRandomNumberGenerator(IEnumerable<int> values) : IRandomNumberGenerator
{
    private readonly Queue<int> _values = new(values);

    public int Next(int minInclusive, int maxExclusive) =>
        _values.Count > 0
            ? _values.Dequeue()
            : throw new InvalidOperationException("ScriptedRandomNumberGenerator ran out of scripted values.");
}
