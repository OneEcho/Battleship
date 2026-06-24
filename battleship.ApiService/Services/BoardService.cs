using battleship.ApiService.Configuration;
using battleship.ApiService.Models;
using battleship.ApiService.Randomness;

namespace battleship.ApiService.Services;

public class BoardService : IBoardService
{
    private const int MaxPlacementAttemptsPerShip = 10_000;
    private static readonly int[] Offsets = [-1, 0, 1];
    
    private readonly IRandomNumberGenerator _rng;
    private readonly GameConfig _config;

    public BoardService(IRandomNumberGenerator randomNumberGenerator, GameConfig config)
    {
        _rng = randomNumberGenerator;
        _config = config;
    }

    public Board GenerateBoard(int gridSize, IReadOnlyList<ShipSpec> shipSpecs)
    {
        var longestShipLength = shipSpecs.Max(s => s.Length);
        if (gridSize < longestShipLength)
            throw new ArgumentOutOfRangeException(nameof(gridSize),
                $"Board size must be at least {longestShipLength} to fit the fleet.");
        
        var newBoard = new Board(gridSize);

        foreach (var shipSpec in shipSpecs)
        {
            var ship = PlaceShip(newBoard, shipSpec);
            newBoard.Ships.Add(ship);
        }
        
        return newBoard;
    }
    
    private Ship PlaceShip(Board board, ShipSpec spec)
    {
        for (var attempt = 0; attempt < MaxPlacementAttemptsPerShip; attempt++)
        {
            var horizontal = _rng.Next(0, 2) == 0;
            
            var maxRow = horizontal ? board.Size - 1 : board.Size - spec.Length;
            var maxCol = horizontal ? board.Size - spec.Length : board.Size - 1;

            if (maxRow < 0 || maxCol < 0) continue;

            var startRow = _rng.Next(0, maxRow + 1);
            var startCol = _rng.Next(0, maxCol + 1);

            var positions = Enumerable.Range(0, spec.Length)
                .Select(i => horizontal
                    ? new Position(startRow, startCol + i)
                    : new Position(startRow + i, startCol))
                .ToList();

            if (!_config.AllowAdjacentShips)
            {
                var adjacentPositions = new List<Position>();

                foreach (var p in positions)
                foreach (var dRow in Offsets)
                foreach (var dCol in Offsets)
                {
                    if (dRow == 0 && dCol == 0) continue;
                    adjacentPositions.Add(new Position(Row: p.Row + dRow, Column: p.Column + dCol));
                }

                if (board.Ships.Any(s => adjacentPositions.Any(s.Occupies))) continue;
            }

            if (board.Ships.Any(s => positions.Any(s.Occupies))) continue;

            return new Ship(spec.Name, positions);
        }

        throw new InvalidOperationException(
            $"Could not place ship '{spec.Name}' (length {spec.Length}) on a {board.Size}x{board.Size} board.");
    }
}