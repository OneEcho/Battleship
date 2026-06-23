using battleship.ApiService.Models;

namespace battleship.Tests;

public class BoardTests
{
    [Test]
    public void InBounds_TrueForEveryCoordinateInsideTheGrid_FalseJustOutside()
    {
        var board = new Board(10);

        Assert.That(board.InBounds(new Position(0, 0)), Is.True);
        Assert.That(board.InBounds(new Position(9, 9)), Is.True);
        Assert.That(board.InBounds(new Position(10, 0)), Is.False);
        Assert.That(board.InBounds(new Position(0, 10)), Is.False);
        Assert.That(board.InBounds(new Position(-1, 0)), Is.False);
    }

    [Test]
    public void IsWon_TrueOnlyWhenEveryShipIsSunk()
    {
        var board = new Board(5);
        var ship = new Ship("Tug", [new Position(0, 0)]);
        board.Ships.Add(ship);

        Assert.That(board.IsWon, Is.False);
        ship.RegisterHit(new Position(0, 0));
        Assert.That(board.IsWon, Is.True);
    }
}
