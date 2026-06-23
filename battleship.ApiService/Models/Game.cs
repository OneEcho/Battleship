namespace battleship.ApiService.Models;

public class Game(Board board)
{
    public Guid Id { get; } = Guid.NewGuid();
    public Board Board { get; } = board;
    public readonly HashSet<Position> ShotRecord = [];
}
