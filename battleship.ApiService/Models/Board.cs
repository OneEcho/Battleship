using battleship.ApiService.Randomness;

namespace battleship.ApiService.Models;

public class Board
{
    private const int MaxPlacementAttemptsPerShip = 10_000;

    private readonly List<Ship> _ships = [];

    public Board(int size) => Size = size;
    
    public int Size { get; }
    public IReadOnlyList<Ship> Ships => _ships;
    public bool AllSunk => _ships.Count > 0 && _ships.All(s => s.IsSunk);

    public bool InBounds(Position p) =>
        p.Row >= 0 && p.Row < Size && p.Column >= 0 && p.Column < Size;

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
            var maxRow = horizontal ? Size - 1 : Size - spec.Length;
            var maxCol = horizontal ? Size - spec.Length : Size - 1;

            if (maxRow < 0 || maxCol < 0) continue;

            var startRow = rng.Next(0, maxRow + 1);
            var startCol = rng.Next(0, maxCol + 1);

            var positions = Enumerable.Range(0, spec.Length)
                .Select(i => horizontal
                    ? new Position(startRow, startCol + i)
                    : new Position(startRow + i, startCol))
                .ToList();

            if (_ships.Any(s => positions.Any(s.Occupies))) continue;

            return new Ship(spec.Name, positions);
        }

        throw new InvalidOperationException(
            $"Could not place ship '{spec.Name}' (length {spec.Length}) on a {Size}x{Size} board.");
    }
}
