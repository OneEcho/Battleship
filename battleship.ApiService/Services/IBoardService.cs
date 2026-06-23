using battleship.ApiService.Models;

namespace battleship.ApiService.Services;

public interface IBoardService
{
    Board GenerateBoard(int gridSize, IReadOnlyList<ShipSpec> shipSpecs);
}