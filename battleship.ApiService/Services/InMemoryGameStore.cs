using System.Collections.Concurrent;
using battleship.ApiService.Models;

namespace battleship.ApiService.Services;

public class InMemoryGameStore : IGameStore
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public void Add(Game game) => _games[game.Id] = game;

    public Game? Get(Guid id) => _games.GetValueOrDefault(id);
}
