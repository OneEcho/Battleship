using battleship.ApiService.Randomness;

namespace battleship.ApiService.Models;

public class Game
{
    private readonly Board _board;
    private readonly HashSet<Position> _shotPositions = new();
    private readonly object _lock = new();

    public Game(Guid id, int boardSize, IReadOnlyList<ShipSpec> fleet, IRandomNumberGenerator rng)
    {
        Id = id;
        BoardSize = boardSize;
        ShipCount = fleet.Count;
        CreatedAtUtc = DateTime.UtcNow;
        _board = new Board(boardSize);
        _board.PlaceFleet(fleet, rng);
    }

    public Guid Id { get; }
    public int BoardSize { get; }
    public int ShipCount { get; }
    public DateTime CreatedAtUtc { get; }
    public DateTime? CompletedAtUtc { get; private set; }

    public int ShotsFired => _shotPositions.Count;
    public bool IsWon => _board.AllSunk;
    public int ShipsRemaining => _board.Ships.Count(s => !s.IsSunk);

    public ShotResult Fire(Position position)
    {
        if (!_board.InBounds(position))
            throw new ArgumentOutOfRangeException(nameof(position), "Shot is outside the board.");

        lock (_lock)
        {
            if (IsWon)
                throw new InvalidOperationException("Game is already won.");

            var isNewShot = _shotPositions.Add(position);
            var ship = _board.ShipAt(position);

            if (ship is not null && isNewShot)
                ship.RegisterHit(position);

            var outcome = ship is null ? ShotOutcome.Miss
                : ship.IsSunk ? ShotOutcome.Sunk
                : ShotOutcome.Hit;

            if (IsWon && CompletedAtUtc is null)
                CompletedAtUtc = DateTime.UtcNow;

            return new ShotResult(
                outcome,
                outcome == ShotOutcome.Sunk ? ship!.Name : null,
                ShotsFired,
                ShipsRemaining,
                IsWon);
        }
    }

    public CellState[][] GetPublicGrid()
    {
        var grid = new CellState[_board.Size][];
        for (var row = 0; row < _board.Size; row++)
            grid[row] = new CellState[_board.Size];

        foreach (var position in _shotPositions)
        {
            var ship = _board.ShipAt(position);
            grid[position.Row][position.Column] = ship switch
            {
                null => CellState.Miss,
                { IsSunk: true } => CellState.Sunk,
                _ => CellState.Hit
            };
        }

        return grid;
    }
}
