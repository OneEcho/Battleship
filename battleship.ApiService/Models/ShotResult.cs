namespace battleship.ApiService.Models;

public record ShotResult(
    ShotOutcome Outcome,
    string? SunkShipName,
    int ShotsFired,
    int ShipsRemaining,
    bool GameWon, bool GameLoss);
