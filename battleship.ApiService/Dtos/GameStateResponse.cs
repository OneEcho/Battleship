using battleship.ApiService.Models;

namespace battleship.ApiService.Dtos;

public record GameStateResponse(
    Guid GameId,
    int BoardSize,
    int ShotsFired,
    int ShipsRemaining,
    bool GameWon,
    CellState[][] Grid);
