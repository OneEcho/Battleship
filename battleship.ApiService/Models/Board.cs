namespace battleship.ApiService.Models;

public class Board
{
    public int Size { get; }
    public readonly List<Ship> Ships = [];

    public Board(int gridSize)
    {
        Size = gridSize;
    }

    public bool InBounds(Position p) =>
        p.Row >= 0 && p.Row < Size && p.Column >= 0 && p.Column < Size;

    public Ship? ShipAt(Position position) => Ships.FirstOrDefault(s => s.Occupies(position));

    public bool IsWon => Ships.All(s => s.IsSunk);

    public CellState[][] GetPublicGrid(IEnumerable<Position> shotRecord)
    {
        var grid = new CellState[Size][];
        for (var row = 0; row < Size; row++)
            grid[row] = new CellState[Size];

        foreach (var position in shotRecord)
        {
            var ship = ShipAt(position);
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
