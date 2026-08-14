using battleship.ApiService.Models;
using battleship.ApiService.Persistence;

namespace battleship.ApiService.Services;

public class GameService(IGameStore gameStore, IBoardService boardService, GameDbContext db) : IGameService
{
    private const int DefaultBoardSize = 10;
    private readonly IReadOnlyList<ShipSpec> _defaultShipSpecs = Fleet.Classic();

    public Game CreateGame(int? boardSize, IReadOnlyList<ShipSpec>? shipSpecs)
    {
        // if there's a current game return that
        var currentGameId = gameStore.GetCurrentGameId();

        if (currentGameId == Guid.Empty)
        {
            var board = boardService.GenerateBoard(boardSize ?? DefaultBoardSize, shipSpecs ?? _defaultShipSpecs);

            var newGame = new Game(board);
            
            gameStore.Add(newGame);
        
            return newGame;
        }
        
        return gameStore.Get(currentGameId);
    }

    public async Task<ShotResult> FireShotAsync(Guid gameId, Position position)
    {
        var game = gameStore.Get(gameId) ?? throw new GameNotFoundException(gameId);

        if (!game.Board.InBounds(position))
            throw new ArgumentOutOfRangeException(nameof(position), "Shot is outside the board.");

        if (game.Board.Ships.All(ship => ship.IsSunk))
            throw new InvalidOperationException("Game is already won.");

        var isNewShot = game.ShotRecord.Add(position);
        var ship = game.Board.ShipAt(position);

        if (ship is not null && isNewShot)
            ship.RegisterHit(position);

        //var isLoss = game.ShotRecord.Count >= 25;

        var outcome = ship is null ? ShotOutcome.Miss
            : ship.IsSunk ? ShotOutcome.Sunk
            : ShotOutcome.Hit;

        var result = new ShotResult(outcome, outcome == ShotOutcome.Sunk ? ship!.Name : null, game.ShotRecord.Count,
            game.Board.Ships.Count(s => !s.IsSunk), game.Board.Ships.All(s => s.IsSunk), false);

        if (result.GameWon)
        {
            db.GameSummaries.Add(new GameSummary()
            {
                GameId = game.Id,
                BoardSize = game.Board.Size,
                CompletedAtUtc = DateTime.UtcNow,
                ShipCount = game.Board.Ships.Count,
                TotalShots = game.ShotRecord.Count
            });
            await db.SaveChangesAsync();
        }
        
        return result;
    }

    public Game GetGame(Guid gameId) => gameStore.Get(gameId) ?? throw new GameNotFoundException(gameId);
}
