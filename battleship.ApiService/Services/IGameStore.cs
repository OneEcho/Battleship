using battleship.ApiService.Models;

namespace battleship.ApiService.Services;

public interface IGameStore
{
    void Add(Game game);
    Game? Get(Guid guid);
    Guid GetCurrentGameId();
}
