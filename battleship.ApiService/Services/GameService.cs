using battleship.ApiService.Configuration;
using battleship.ApiService.Models;
using battleship.ApiService.Persistence;
using battleship.ApiService.Randomness;

namespace battleship.ApiService.Services;

public class GameService(IGameStore gameStore, IRandomNumberGenerator rng, GameDbContext db, GameConfig config) : IGameService
{
    private const int DefaultBoardSize = 10;

    public Game CreateGame(int? boardSize)
    {
        var fleet = Fleet.Classic();
        var size = boardSize ?? DefaultBoardSize;
        var longestShipLength = fleet.Max(s => s.Length);

        if (size < longestShipLength)
            throw new ArgumentOutOfRangeException(nameof(boardSize),
                $"Board size must be at least {longestShipLength} to fit the fleet.");

        var game = new Game(Guid.NewGuid(), size, fleet, rng, config.AllowAdjacentShips);
        gameStore.Add(game);
        return game;
    }

    public async Task<ShotResult> FireShotAsync(Guid gameId, Position position)
    {
        var game = gameStore.Get(gameId) ?? throw new GameNotFoundException(gameId);
        var result = game.Fire(position);

        if (result.GameWon)
        {
            db.GameSummaries.Add(new GameSummary
            {
                GameId = game.Id,
                BoardSize = game.BoardSize,
                ShipCount = game.ShipCount,
                TotalShots = result.ShotsFired,
                CompletedAtUtc = game.CompletedAtUtc!.Value
            });
            await db.SaveChangesAsync();
        }

        return result;
    }

    public Game GetGame(Guid gameId) => gameStore.Get(gameId) ?? throw new GameNotFoundException(gameId);
}
