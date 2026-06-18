using battleship.ApiService.Models;
using battleship.ApiService.Services;

namespace battleship.Tests.Fakes;

// A scripted IGameService stand-in so controller tests can assert HTTP-shaping
// logic (status codes, response bodies) without a real IGameStore/RNG/DbContext.
public class FakeGameService : IGameService
{
    public Game? GameToReturn { get; set; }
    public ShotResult? ShotResultToReturn { get; set; }
    public Exception? ExceptionToThrow { get; set; }

    public Game CreateGame(int? boardSize) =>
        ExceptionToThrow is not null ? throw ExceptionToThrow : GameToReturn!;

    public Task<ShotResult> FireShotAsync(Guid gameId, Position position) =>
        ExceptionToThrow is not null ? throw ExceptionToThrow : Task.FromResult(ShotResultToReturn!);

    public Game GetGame(Guid gameId) =>
        ExceptionToThrow is not null ? throw ExceptionToThrow : GameToReturn!;
}
