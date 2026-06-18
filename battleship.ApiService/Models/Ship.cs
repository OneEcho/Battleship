namespace battleship.ApiService.Models;

public class Ship(string name, IReadOnlyList<Position> positions)
{
    private readonly HashSet<Position> _hits = [];

    public string Name { get; } = name;
    public IReadOnlyList<Position> Positions { get; } = positions;
    public int Length => Positions.Count;
    
    public bool IsSunk => _hits.Count >= Positions.Count;

    public bool Occupies(Position position) => Positions.Contains(position);

    public void RegisterHit(Position position) => _hits.Add(position);
}
