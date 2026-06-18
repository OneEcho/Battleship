namespace battleship.ApiService.Services;

public class GameNotFoundException(Guid gameId) : Exception($"Game '{gameId}' was not found.");
