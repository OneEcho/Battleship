namespace battleship.ApiService.Dtos;

public record FireShotResponse(
    string Result,
    string? SunkShip,
    int ShotsFired,
    int ShipsRemaining,
    bool GameWon,
    bool GameLoss);
