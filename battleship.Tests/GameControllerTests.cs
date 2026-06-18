using battleship.ApiService.Controllers;
using battleship.ApiService.Dtos;
using battleship.ApiService.Models;
using battleship.ApiService.Services;
using battleship.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;

namespace battleship.Tests;

public class GameControllerTests
{
    private static Game CreateTestGame() =>
        new(Guid.NewGuid(), TestFleet.BoardSize, TestFleet.Ships, TestFleet.Rng(), allowAdjacentShips: true);

    [Test]
    public void CreateGame_ReturnsOkWithGameDetails()
    {
        var game = CreateTestGame();
        var controller = new GameController(new FakeGameService { GameToReturn = game });

        var result = controller.CreateGame(null);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var response = ok!.Value as CreateGameResponse;
        Assert.That(response!.GameId, Is.EqualTo(game.Id));
        Assert.That(response.BoardSize, Is.EqualTo(game.BoardSize));
    }

    [Test]
    public void CreateGame_BoardTooSmall_ReturnsBadRequest()
    {
        var controller = new GameController(new FakeGameService
        {
            ExceptionToThrow = new ArgumentOutOfRangeException("boardSize")
        });

        var result = controller.CreateGame(new CreateGameRequest(1));

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task FireShot_ReturnsOkWithShotResult()
    {
        var controller = new GameController(new FakeGameService
        {
            ShotResultToReturn = new ShotResult(ShotOutcome.Hit, null, 1, 5, false)
        });

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(0, 0));

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var response = ok!.Value as FireShotResponse;
        Assert.That(response!.Result, Is.EqualTo("hit"));
        Assert.That(response.ShipsRemaining, Is.EqualTo(5));
    }

    [Test]
    public async Task FireShot_UnknownGame_ReturnsNotFound()
    {
        var controller = new GameController(new FakeGameService
        {
            ExceptionToThrow = new GameNotFoundException(Guid.NewGuid())
        });

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(0, 0));

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task FireShot_OutOfBounds_ReturnsBadRequest()
    {
        var controller = new GameController(new FakeGameService
        {
            ExceptionToThrow = new ArgumentOutOfRangeException("position")
        });

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(99, 0));

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task FireShot_GameAlreadyWon_ReturnsConflict()
    {
        var controller = new GameController(new FakeGameService
        {
            ExceptionToThrow = new InvalidOperationException("Game is already won.")
        });

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(0, 0));

        Assert.That(result.Result, Is.InstanceOf<ConflictObjectResult>());
    }

    [Test]
    public void GetGame_ReturnsOkWithGameState()
    {
        var game = CreateTestGame();
        var controller = new GameController(new FakeGameService { GameToReturn = game });

        var result = controller.GetGame(game.Id);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var response = ok!.Value as GameStateResponse;
        Assert.That(response!.GameId, Is.EqualTo(game.Id));
        Assert.That(response.BoardSize, Is.EqualTo(game.BoardSize));
    }

    [Test]
    public void GetGame_UnknownGame_ReturnsNotFound()
    {
        var controller = new GameController(new FakeGameService
        {
            ExceptionToThrow = new GameNotFoundException(Guid.NewGuid())
        });

        var result = controller.GetGame(Guid.NewGuid());

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }
}
