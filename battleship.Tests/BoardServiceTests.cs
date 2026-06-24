using battleship.ApiService.Configuration;
using battleship.ApiService.Models;
using battleship.ApiService.Randomness;
using battleship.ApiService.Services;

namespace battleship.Tests;

public class BoardServiceTests
{
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(42)]
    [TestCase(12345)]
    public void GenerateBoard_AllShipsAreInBounds(int seed)
    {
        var boardService = new BoardService(new SystemRandomNumberGenerator(seed), new GameConfig());
        var board = boardService.GenerateBoard(10, Fleet.Classic());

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
    public void GenerateBoard_NoTwoShipsOverlap(int seed)
    {
        var boardService = new BoardService(new SystemRandomNumberGenerator(seed), new GameConfig());
        var board = boardService.GenerateBoard(10, Fleet.Classic());

        var allPositions = board.Ships.SelectMany(s => s.Positions).ToList();
        var distinctPositions = allPositions.Distinct().ToList();

        Assert.That(distinctPositions, Has.Count.EqualTo(allPositions.Count),
            "Two or more ships occupy the same cell.");
    }

    [Test]
    public void GenerateBoard_ProducesShipsMatchingTheRequestedSpecs()
    {
        var boardService = new BoardService(new SystemRandomNumberGenerator(42), new GameConfig());
        var board = boardService.GenerateBoard(10, Fleet.Classic());

        Assert.That(board.Ships, Has.Count.EqualTo(Fleet.Classic().Count));
        var lengths = board.Ships.Select(s => s.Length).OrderBy(l => l).ToList();
        var expectedLengths = Fleet.Classic().Select(s => s.Length).OrderBy(l => l).ToList();
        Assert.That(lengths, Is.EqualTo(expectedLengths));
    }

    [Test]
    public void GenerateBoard_SameSeed_ProducesIdenticalPlacement()
    {
        var boardServiceA = new BoardService(new SystemRandomNumberGenerator(777), new GameConfig());
        var boardA = boardServiceA.GenerateBoard(10, Fleet.Classic());

        var boardServiceB = new BoardService(new SystemRandomNumberGenerator(777), new GameConfig());
        var boardB = boardServiceB.GenerateBoard(10, Fleet.Classic());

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
    public void GenerateBoard_WithAdjacentShipsDisallowed_NoTwoShipsTouch(int seed)
    {
        var boardService = new BoardService(new SystemRandomNumberGenerator(seed),
            new GameConfig(AllowAdjacentShips: false));
        var board = boardService.GenerateBoard(10, Fleet.Classic());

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

    [Test]
    public void GenerateBoard_BoardSmallerThanLongestShip_Throws()
    {
        var boardService = new BoardService(new SystemRandomNumberGenerator(1), new GameConfig());

        Assert.Throws<ArgumentOutOfRangeException>(() => boardService.GenerateBoard(2, Fleet.Classic()));
    }
}
