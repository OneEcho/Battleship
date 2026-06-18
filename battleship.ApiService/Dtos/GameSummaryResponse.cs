namespace battleship.ApiService.Dtos;

public record GameSummaryResponse(
    int Id,
    Guid GameId,
    int BoardSize,
    int ShipCount,
    int TotalShots,
    DateTime CompletedAtUtc);
