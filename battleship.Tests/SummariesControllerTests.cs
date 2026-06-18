using battleship.ApiService.Controllers;
using battleship.ApiService.Dtos;
using battleship.ApiService.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace battleship.Tests;

public class SummariesControllerTests
{
    private static GameDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new GameDbContext(options);
    }

    [Test]
    public async Task GetSummaries_ReturnsNewestCompletedGameFirst()
    {
        await using var db = CreateInMemoryDb();
        db.GameSummaries.AddRange(
            new GameSummary { GameId = Guid.NewGuid(), BoardSize = 10, ShipCount = 5, TotalShots = 40, CompletedAtUtc = new DateTime(2026, 1, 1) },
            new GameSummary { GameId = Guid.NewGuid(), BoardSize = 10, ShipCount = 5, TotalShots = 30, CompletedAtUtc = new DateTime(2026, 2, 1) });
        await db.SaveChangesAsync();

        var controller = new SummariesController(db);
        var result = await controller.GetSummaries();

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var summaries = ok!.Value as IReadOnlyList<GameSummaryResponse>;
        Assert.That(summaries!.Select(s => s.TotalShots), Is.EqualTo([30, 40]));
    }

    [Test]
    public async Task GetSummaries_NoCompletedGames_ReturnsEmptyList()
    {
        using var db = CreateInMemoryDb();
        var controller = new SummariesController(db);

        var result = await controller.GetSummaries();

        var ok = result.Result as OkObjectResult;
        var summaries = ok!.Value as IReadOnlyList<GameSummaryResponse>;
        Assert.That(summaries, Is.Empty);
    }
}
