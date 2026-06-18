using battleship.ApiService.Configuration;
using battleship.ApiService.Models;
using battleship.ApiService.Persistence;
using battleship.ApiService.Randomness;
using battleship.ApiService.Services;
using Microsoft.EntityFrameworkCore;

namespace battleship.Tests;

public class PersistenceTests
{
    [Test]
    public async Task FireShotAsync_OnWinningShot_PersistsGameSummaryWithCorrectShotCount()
    {
        const int seed = 12345;
        const int boardSize = 10;

        // System.Random with a given seed always produces the same sequence, so placing a
        // fleet on a throwaway probe board with a freshly-seeded RNG tells us exactly where
        // GameService's own freshly-seeded RNG will place the same fleet.
        var probeBoard = new Board(boardSize);
        probeBoard.PlaceFleet(Fleet.Classic(), new SystemRandomNumberGenerator(seed));
        var allShipPositions = probeBoard.Ships.SelectMany(s => s.Positions).ToList();

        var dbOptions = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var db = new GameDbContext(dbOptions);

        var gameService = new GameService(new InMemoryGameStore(), new SystemRandomNumberGenerator(seed), db, new GameConfig());
        var game = gameService.CreateGame(boardSize);

        ShotResult? lastResult = null;
        foreach (var position in allShipPositions)
        {
            lastResult = await gameService.FireShotAsync(game.Id, position);
        }

        Assert.That(lastResult!.GameWon, Is.True);

        var summary = db.GameSummaries.Single();
        Assert.That(summary.GameId, Is.EqualTo(game.Id));
        Assert.That(summary.BoardSize, Is.EqualTo(boardSize));
        Assert.That(summary.ShipCount, Is.EqualTo(Fleet.Classic().Count));
        Assert.That(summary.TotalShots, Is.EqualTo(allShipPositions.Count));
    }

    [Test]
    public async Task FireShotAsync_OnNonWinningShot_DoesNotPersistASummary()
    {
        var dbOptions = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new GameDbContext(dbOptions);

        var gameService = new GameService(new InMemoryGameStore(), new SystemRandomNumberGenerator(1), db, new GameConfig());
        var game = gameService.CreateGame(10);

        await gameService.FireShotAsync(game.Id, new Position(0, 0));

        Assert.That(db.GameSummaries.Any(), Is.False);
    }
}
