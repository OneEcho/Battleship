using battleship.ApiService.Models;

namespace battleship.ApiService.Services;

public interface IGameService
{
    Game CreateGame(int? boardSize, IReadOnlyList<ShipSpec>? shipSpecs);
    Task<ShotResult> FireShotAsync(Guid gameId, Position position);
    Game GetGame(Guid gameId);
}