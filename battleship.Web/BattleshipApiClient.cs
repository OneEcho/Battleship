namespace battleship.Web;

public class BattleshipApiClient(HttpClient httpClient)
{
    public async Task<CreateGameResponse> CreateGameAsync(int boardSize = 10, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync("/games", new { boardSize }, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CreateGameResponse>(ct))!;
    }

    public async Task<FireShotResponse> FireShotAsync(Guid gameId, int x, int y, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/games/{gameId}/shots", new { x, y }, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<FireShotResponse>(ct))!;
    }

    public async Task<GameStateResponse> GetGameAsync(Guid gameId, CancellationToken ct = default)
    {
        var response = await httpClient.GetAsync($"/games/{gameId}", ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<GameStateResponse>(ct))!;
    }

    public async Task<IReadOnlyList<GameSummaryResponse>> GetGameSummariesAsync(CancellationToken ct = default)
    {
        var response = await httpClient.GetAsync("/summaries", ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<IReadOnlyList<GameSummaryResponse>>(
            cancellationToken: ct))!;
    }
}

public enum CellState
{
    Empty,
    Miss,
    Hit,
    Sunk
}

public record CreateGameResponse(Guid GameId, int BoardSize);

public record FireShotResponse(string Result, string? SunkShip, int ShotsFired, int ShipsRemaining, bool GameWon, bool GameLoss);

public record GameStateResponse(
    Guid GameId,
    int BoardSize,
    int ShotsFired,
    int ShipsRemaining,
    bool GameWon,
    CellState[][] Grid);

public record GameSummaryResponse(
    int Id,
    Guid GameId,
    int BoardSize,
    int ShipCount,
    int TotalShots,
    DateTime CompletedAtUtc);
