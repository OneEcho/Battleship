using battleship.ApiService.Models;
using battleship.Tests.Fakes;

namespace battleship.Tests;

public class EdgeCaseTests
{
    private static Game CreateGame() =>
        new(Guid.NewGuid(), TestFleet.BoardSize, TestFleet.Ships, TestFleet.Rng(), allowAdjacentShips: true);

    [Test]
    public void Fire_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        var game = CreateGame();

        Assert.Throws<ArgumentOutOfRangeException>(() => game.Fire(new Position(-1, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.Fire(new Position(0, TestFleet.BoardSize)));
    }

    [Test]
    public void Fire_SameCellTwice_IsIdempotentAndDoesNotDoubleCountShots()
    {
        var game = CreateGame();

        var first = game.Fire(TestFleet.SkiffCellA);
        var second = game.Fire(TestFleet.SkiffCellA);

        Assert.That(second.Outcome, Is.EqualTo(first.Outcome));
        Assert.That(game.ShotsFired, Is.EqualTo(1));
    }

    [Test]
    public void Fire_RepeatedSunkShot_StillReportsSunk()
    {
        var game = CreateGame();

        game.Fire(TestFleet.SkiffCellA);
        game.Fire(TestFleet.SkiffCellB);
        var repeat = game.Fire(TestFleet.SkiffCellA);

        Assert.That(repeat.Outcome, Is.EqualTo(ShotOutcome.Sunk));
        Assert.That(game.ShotsFired, Is.EqualTo(2));
    }

    [Test]
    public void Fire_AfterGameWon_ThrowsInvalidOperationException()
    {
        var game = CreateGame();

        game.Fire(TestFleet.SkiffCellA);
        game.Fire(TestFleet.SkiffCellB);
        game.Fire(TestFleet.TugCell); // wins the game

        Assert.Throws<InvalidOperationException>(() => game.Fire(new Position(5, 5)));
    }
}
