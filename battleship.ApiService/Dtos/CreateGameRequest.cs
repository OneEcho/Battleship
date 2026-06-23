namespace battleship.ApiService.Dtos;

public record CreateGameRequest(int? BoardSize, string? FleetSpec);
