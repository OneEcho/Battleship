using battleship.ApiService.Dtos;
using battleship.ApiService.Models;
using battleship.ApiService.Services;
using Microsoft.AspNetCore.Mvc;

namespace battleship.ApiService.Controllers;

[ApiController]
[Route("games")]
public class GameController(IGameService gameService) : ControllerBase
{
    [HttpPost]
    public ActionResult<CreateGameResponse> CreateGame([FromBody] CreateGameRequest? request)
    {
        try
        {
            var game = gameService.CreateGame(request?.BoardSize, Fleet.GetFleetSpec(request?.FleetSpec));
            return Ok(new CreateGameResponse(game.Id, game.Board.Size));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // x maps to Column, y maps to Row.
    [HttpPost("{gameId:guid}/shots")]
    public async Task<ActionResult<FireShotResponse>> FireShot(Guid gameId, [FromBody] FireShotRequest request)
    {
        try
        {
            var result = await gameService.FireShotAsync(gameId, new Position(Row: request.Y, Column: request.X));

            return Ok(new FireShotResponse(
                result.Outcome.ToString().ToLowerInvariant(),
                result.SunkShipName,
                result.ShotsFired,
                result.ShipsRemaining,
                result.GameWon,
                result.GameLoss));
        }
        catch (GameNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentOutOfRangeException)
        {
            return BadRequest("Shot is outside the board.");
        }
        catch (InvalidOperationException)
        {
            return Conflict("Game is already won.");
        }
    }

    [HttpGet("{gameId:guid}")]
    public ActionResult<GameStateResponse> GetGame(Guid gameId)
    {
        try
        {
            var game = gameService.GetGame(gameId);

            return Ok(new GameStateResponse(
                game.Id,
                game.Board.Size,
                game.ShotRecord.Count,
                game.Board.Ships.Count(s => !s.IsSunk),
                game.Board.IsWon,
                game.Board.GetPublicGrid(game.ShotRecord)));
        }
        catch (GameNotFoundException)
        {
            return NotFound();
        }
    }
}
