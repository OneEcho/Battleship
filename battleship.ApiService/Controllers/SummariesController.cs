using battleship.ApiService.Dtos;
using battleship.ApiService.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace battleship.ApiService.Controllers;

[ApiController]
[Route("summaries")]
public class SummariesController(GameDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameSummaryResponse>>> GetSummaries()
    {
        var summaries = await db.GameSummaries
            .OrderByDescending(s => s.CompletedAtUtc)
            .Select(s => new GameSummaryResponse(s.Id, s.GameId, s.BoardSize, s.ShipCount, s.TotalShots, s.CompletedAtUtc))
            .ToListAsync();

        return Ok(summaries);
    }
}
