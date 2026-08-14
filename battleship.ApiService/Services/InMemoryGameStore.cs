using System.Collections.Concurrent;
using battleship.ApiService.Models;

namespace battleship.ApiService.Services;

public class InMemoryGameStore : IGameStore
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();
    
    public Guid CurrentGame { get; set; }

    public void Add(Game game)
    {
        if (CurrentGame == Guid.Empty)
        {
            CurrentGame = game.Id;
        }
        
        _games[game.Id] = game;
    }

    public Game? Get(Guid gameId)
    {
        return _games.GetValueOrDefault(gameId);
    }

    public Guid GetCurrentGameId() => CurrentGame;
}
