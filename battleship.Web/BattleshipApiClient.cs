namespace battleship.Web;

public class BattleshipApiClient(HttpClient httpClient)
{
    public async Task<CreateGameResponse> CreateGameAsync(CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync("/games", new { }, ct);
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
}

public enum CellState
{
    Empty,
    Miss,
    Hit,
    Sunk
}

public record CreateGameResponse(Guid GameId, int BoardSize);

public record FireShotResponse(string Result, string? SunkShip, int ShotsFired, int ShipsRemaining, bool GameWon);

public record GameStateResponse(
    Guid GameId,
    int BoardSize,
    int ShotsFired,
    int ShipsRemaining,
    bool GameWon,
    CellState[][] Grid);
