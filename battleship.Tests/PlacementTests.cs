using battleship.ApiService.Models;
using battleship.ApiService.Randomness;

namespace battleship.Tests;

public class PlacementTests
{
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(42)]
    [TestCase(12345)]
    public void PlaceFleet_AllShipsAreInBounds(int seed)
    {
        var board = new Board(10);
        board.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(seed));

        foreach (var ship in board.Ships)
        {
            foreach (var position in ship.Positions)
            {
                Assert.That(board.InBounds(position), Is.True,
                    $"Ship '{ship.Name}' has a position {position} outside the board.");
            }
        }
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(42)]
    [TestCase(12345)]
    public void PlaceFleet_NoTwoShipsOverlap(int seed)
    {
        var board = new Board(10);
        board.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(seed));

        var allPositions = board.Ships.SelectMany(s => s.Positions).ToList();
        var distinctPositions = allPositions.Distinct().ToList();

        Assert.That(distinctPositions.Count, Is.EqualTo(allPositions.Count),
            "Two or more ships occupy the same cell.");
    }

    [Test]
    public void PlaceFleet_ProducesShipsMatchingTheRequestedSpecs()
    {
        var board = new Board(10);
        board.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(42));

        Assert.That(board.Ships.Count, Is.EqualTo(Fleet.Classic().Count));
        var lengths = board.Ships.Select(s => s.Length).OrderBy(l => l).ToList();
        var expectedLengths = Fleet.Classic().Select(s => s.Length).OrderBy(l => l).ToList();
        Assert.That(lengths, Is.EqualTo(expectedLengths));
    }

    [Test]
    public void PlaceFleet_SameSeed_ProducesIdenticalPlacement()
    {
        var boardA = new Board(10);
        boardA.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(777));

        var boardB = new Board(10);
        boardB.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(777));

        var positionsA = boardA.Ships
            .OrderBy(s => s.Name)
            .SelectMany(s => s.Positions.Select(p => (s.Name, p.Row, p.Column)))
            .ToList();

        var positionsB = boardB.Ships
            .OrderBy(s => s.Name)
            .SelectMany(s => s.Positions.Select(p => (s.Name, p.Row, p.Column)))
            .ToList();

        Assert.That(positionsA, Is.EqualTo(positionsB));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(42)]
    [TestCase(12345)]
    public void PlaceFleet_WithAdjacentShipsDisallowed_NoTwoShipsTouch(int seed)
    {
        var board = new Board(10, allowAdjacentShips: false);
        board.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(seed));

        foreach (var shipA in board.Ships)
        foreach (var shipB in board.Ships)
        {
            if (shipA == shipB) continue;

            foreach (var positionA in shipA.Positions)
            foreach (var positionB in shipB.Positions)
            {
                var rowDistance = Math.Abs(positionA.Row - positionB.Row);
                var colDistance = Math.Abs(positionA.Column - positionB.Column);

                Assert.That(rowDistance > 1 || colDistance > 1, Is.True,
                    $"Ship '{shipA.Name}' at {positionA} touches ship '{shipB.Name}' at {positionB}, " +
                    "including diagonally.");
            }
        }
    }
}
