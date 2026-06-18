using battleship.ApiService.Models;
using battleship.Tests.Fakes;

namespace battleship.Tests;

public class ShotResolutionTests
{
    private static Game CreateGame() =>
        new(Guid.NewGuid(), TestFleet.BoardSize, TestFleet.Ships, TestFleet.Rng(), allowAdjacentShips: true);

    [Test]
    public void Fire_OnEmptyCell_ReturnsMiss()
    {
        var game = CreateGame();

        var result = game.Fire(new Position(5, 5));

        Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Miss));
        Assert.That(result.SunkShipName, Is.Null);
        Assert.That(result.GameWon, Is.False);
    }

    [Test]
    public void Fire_OnShipCell_ReturnsHit_WhenShipNotFullyHitYet()
    {
        var game = CreateGame();

        var result = game.Fire(TestFleet.SkiffCellA);

        Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Hit));
        Assert.That(result.SunkShipName, Is.Null);
        Assert.That(result.GameWon, Is.False);
    }

    [Test]
    public void Fire_OnLastCellOfShip_ReturnsSunkWithShipName()
    {
        var game = CreateGame();

        game.Fire(TestFleet.SkiffCellA);
        var result = game.Fire(TestFleet.SkiffCellB);

        Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Sunk));
        Assert.That(result.SunkShipName, Is.EqualTo("Skiff"));
        Assert.That(result.GameWon, Is.False);
    }

    [Test]
    public void Fire_SinkingEveryShip_WinsTheGame()
    {
        var game = CreateGame();

        game.Fire(TestFleet.SkiffCellA);
        game.Fire(TestFleet.SkiffCellB);
        var result = game.Fire(TestFleet.TugCell);

        Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Sunk));
        Assert.That(result.SunkShipName, Is.EqualTo("Tug"));
        Assert.That(result.GameWon, Is.True);
        Assert.That(game.IsWon, Is.True);
        Assert.That(game.ShipsRemaining, Is.EqualTo(0));
        Assert.That(game.CompletedAtUtc, Is.Not.Null);
    }

    [Test]
    public void Fire_TracksShotsFiredAndShipsRemaining()
    {
        var game = CreateGame();

        game.Fire(new Position(5, 5)); // miss
        game.Fire(TestFleet.SkiffCellA); // hit

        Assert.That(game.ShotsFired, Is.EqualTo(2));
        Assert.That(game.ShipsRemaining, Is.EqualTo(2)); // Skiff not sunk yet, Tug untouched
    }
}
