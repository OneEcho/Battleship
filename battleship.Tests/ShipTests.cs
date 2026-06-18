using battleship.ApiService.Models;

namespace battleship.Tests;

public class ShipTests
{
    private static Ship CreateThreeCellShip() => new("Cruiser",
        [new Position(0, 0), new Position(0, 1), new Position(0, 2)]);

    [Test]
    public void IsSunk_FalseWhenNoHitsRegistered()
    {
        var ship = CreateThreeCellShip();
        Assert.That(ship.IsSunk, Is.False);
    }

    [Test]
    public void IsSunk_FalseWhenSomeButNotAllCellsHit()
    {
        var ship = CreateThreeCellShip();
        ship.RegisterHit(new Position(0, 0));
        ship.RegisterHit(new Position(0, 1));

        Assert.That(ship.IsSunk, Is.False);
    }

    [Test]
    public void IsSunk_TrueWhenAllCellsHit()
    {
        var ship = CreateThreeCellShip();
        ship.RegisterHit(new Position(0, 0));
        ship.RegisterHit(new Position(0, 1));
        ship.RegisterHit(new Position(0, 2));

        Assert.That(ship.IsSunk, Is.True);
    }

    [Test]
    public void RegisterHit_SamePositionTwice_DoesNotCountTwice()
    {
        var ship = CreateThreeCellShip();
        ship.RegisterHit(new Position(0, 0));
        ship.RegisterHit(new Position(0, 0));
        ship.RegisterHit(new Position(0, 1));

        Assert.That(ship.IsSunk, Is.False);
    }

    [Test]
    public void Occupies_TrueOnlyForShipPositions()
    {
        var ship = CreateThreeCellShip();

        Assert.That(ship.Occupies(new Position(0, 1)), Is.True);
        Assert.That(ship.Occupies(new Position(1, 1)), Is.False);
    }
}
