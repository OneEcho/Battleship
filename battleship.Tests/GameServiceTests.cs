using battleship.ApiService.Configuration;
using battleship.ApiService.Models;
using battleship.ApiService.Persistence;
using battleship.ApiService.Randomness;
using battleship.ApiService.Services;
using battleship.Tests.Fakes;
using Microsoft.EntityFrameworkCore;

namespace battleship.Tests;

public class GameServiceTests
{
    private static GameService CreateService() =>
        new(new InMemoryGameStore(), TestFleet.NewBoardService(),
            new GameDbContext(new DbContextOptionsBuilder<GameDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options));

    private static Game CreateTestGame(GameService service) =>
        service.CreateGame(TestFleet.BoardSize, TestFleet.Ships);
    
    [Test]
    public async Task FireShotAsync_OnEmptyCell_ReturnsMiss()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        var result = await service.FireShotAsync(game.Id, new Position(5, 5));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Miss));
            Assert.That(result.SunkShipName, Is.Null);
            Assert.That(result.GameWon, Is.False);
        }
    }

    [Test]
    public async Task FireShotAsync_OnShipCell_ReturnsHit_WhenShipNotFullySunkYet()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        var result = await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Hit));
            Assert.That(result.SunkShipName, Is.Null);
            Assert.That(result.GameWon, Is.False);
        }
    }

    [Test]
    public async Task FireShotAsync_OnLastCellOfShip_ReturnsSunkWithShipName()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);
        var result = await service.FireShotAsync(game.Id, TestFleet.SkiffCellB);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Sunk));
            Assert.That(result.SunkShipName, Is.EqualTo("Skiff"));
            Assert.That(result.GameWon, Is.False);
        }
    }

    [Test]
    public async Task FireShotAsync_SinkingEveryShip_WinsTheGame()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);
        await service.FireShotAsync(game.Id, TestFleet.SkiffCellB);
        var result = await service.FireShotAsync(game.Id, TestFleet.TugCell);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Outcome, Is.EqualTo(ShotOutcome.Sunk));
            Assert.That(result.SunkShipName, Is.EqualTo("Tug"));
            Assert.That(result.GameWon, Is.True);
            Assert.That(result.ShipsRemaining, Is.EqualTo(0));
        }
    }

    [Test]
    public async Task FireShotAsync_TracksShotsFiredAndShipsRemaining()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        await service.FireShotAsync(game.Id, new Position(5, 5)); // miss
        var result = await service.FireShotAsync(game.Id, TestFleet.SkiffCellA); // hit

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ShotsFired, Is.EqualTo(2));
            Assert.That(result.ShipsRemaining, Is.EqualTo(2)); // Skiff not sunk yet, Tug untouched
        }
    }

    [Test]
    public void FireShotAsync_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.FireShotAsync(game.Id, new Position(-1, 0)));
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.FireShotAsync(game.Id, new Position(0, TestFleet.BoardSize)));
    }

    [Test]
    public async Task FireShotAsync_SameCellTwice_IsIdempotentAndDoesNotDoubleCountShots()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        var first = await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);
        var second = await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(second.Outcome, Is.EqualTo(first.Outcome));
            Assert.That(second.ShotsFired, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task FireShotAsync_AfterGameWon_ThrowsInvalidOperationException()
    {
        var service = CreateService();
        var game = CreateTestGame(service);

        await service.FireShotAsync(game.Id, TestFleet.SkiffCellA);
        await service.FireShotAsync(game.Id, TestFleet.SkiffCellB);
        await service.FireShotAsync(game.Id, TestFleet.TugCell); // wins the game

        Assert.ThrowsAsync<InvalidOperationException>(
            () => service.FireShotAsync(game.Id, new Position(5, 5)));
    }

    [Test]
    public void FireShotAsync_UnknownGame_ThrowsGameNotFoundException()
    {
        var service = CreateService();

        Assert.ThrowsAsync<GameNotFoundException>(
            () => service.FireShotAsync(Guid.NewGuid(), new Position(0, 0)));
    }

    [Test]
    public void CreateGame_NullArgs_UsesDefaultBoardSizeAndClassicFleet()
    {
        // Fleet.Classic() has 5 ships and needs far more RNG draws than TestFleet's scripted
        // queue provides, so this uses a real seeded RNG instead of CreateService()'s fake.
        var db = new GameDbContext(new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var boardService = new BoardService(new SystemRandomNumberGenerator(1), new GameConfig());
        var service = new GameService(new InMemoryGameStore(), boardService, db);

        var game = service.CreateGame(null, null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(game.Board.Size, Is.EqualTo(10));
            Assert.That(game.Board.Ships.Count, Is.EqualTo(Fleet.Classic().Count));
        }
    }
}
