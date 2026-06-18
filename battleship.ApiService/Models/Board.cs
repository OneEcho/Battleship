using battleship.ApiService.Randomness;

namespace battleship.ApiService.Models;

public class Board
{
    private const int MaxPlacementAttemptsPerShip = 10_000;
    private static readonly int[] Offsets = [-1, 0, 1];

    private readonly List<Ship> _ships = [];
    private readonly bool _allowAdjacentShips;
    private readonly int _size;

    public Board(int size, bool allowAdjacentShips = true)
    {
        _size = size;
        _allowAdjacentShips = allowAdjacentShips;
    }

    public IReadOnlyList<Ship> Ships => _ships;

    public bool InBounds(Position p) =>
        p.Row >= 0 && p.Row < _size && p.Column >= 0 && p.Column < _size;

    public Ship? ShipAt(Position position) => _ships.FirstOrDefault(s => s.Occupies(position));

    public void PlaceFleet(IReadOnlyList<ShipSpec> fleet, IRandomNumberGenerator rng)
    {
        foreach (var spec in fleet.OrderByDescending(s => s.Length))
        {
            _ships.Add(PlaceShip(spec, rng));
        }
    }

    private Ship PlaceShip(ShipSpec spec, IRandomNumberGenerator rng)
    {
        for (var attempt = 0; attempt < MaxPlacementAttemptsPerShip; attempt++)
        {
            var horizontal = rng.Next(0, 2) == 0;
            var maxRow = horizontal ? _size - 1 : _size - spec.Length;
            var maxCol = horizontal ? _size - spec.Length : _size - 1;

            if (maxRow < 0 || maxCol < 0) continue;

            var startRow = rng.Next(0, maxRow + 1);
            var startCol = rng.Next(0, maxCol + 1);

            var positions = Enumerable.Range(0, spec.Length)
                .Select(i => horizontal
                    ? new Position(startRow, startCol + i)
                    : new Position(startRow + i, startCol))
                .ToList();

            if (!_allowAdjacentShips)
            {
                var adjacentPositions = new List<Position>();

                foreach (var p in positions)
                foreach (var dRow in Offsets)
                foreach (var dCol in Offsets)
                {
                    if (dRow == 0 && dCol == 0) continue;
                    adjacentPositions.Add(new Position(Row: p.Row + dRow, Column: p.Column + dCol));
                }

                if (_ships.Any(s => adjacentPositions.Any(s.Occupies))) continue;
            }

            if (_ships.Any(s => positions.Any(s.Occupies))) continue;

            return new Ship(spec.Name, positions);
        }

        throw new InvalidOperationException(
            $"Could not place ship '{spec.Name}' (length {spec.Length}) on a {_size}x{_size} board.");
    }
}
