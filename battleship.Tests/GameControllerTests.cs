using battleship.ApiService.Controllers;
using battleship.ApiService.Dtos;
using battleship.ApiService.Models;
using battleship.ApiService.Services;
using battleship.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace battleship.Tests;

public class GameControllerTests
{
    private static Game CreateTestGame() => new(TestFleet.KnownBoard());

    [Test]
    public void CreateGame_ReturnsOkWithGameDetails()
    {
        var game = CreateTestGame();
        var service = new Mock<IGameService>();
        service.Setup(s => s.CreateGame(It.IsAny<int?>(), It.IsAny<IReadOnlyList<ShipSpec>>()))
            .Returns(game);
        var controller = new GameController(service.Object);

        var result = controller.CreateGame(null);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var response = ok!.Value as CreateGameResponse;
        Assert.That(response!.GameId, Is.EqualTo(game.Id));
        Assert.That(response.BoardSize, Is.EqualTo(game.Board.Size));
    }

    [Test]
    public void CreateGame_BoardTooSmall_ReturnsBadRequest()
    {
        var service = new Mock<IGameService>();
        service.Setup(s => s.CreateGame(It.IsAny<int?>(), It.IsAny<IReadOnlyList<ShipSpec>>()))
            .Throws(new ArgumentOutOfRangeException("boardSize"));
        var controller = new GameController(service.Object);

        var result = controller.CreateGame(new CreateGameRequest(1, null));

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task FireShot_ReturnsOkWithShotResult()
    {
        var service = new Mock<IGameService>();
        service.Setup(s => s.FireShotAsync(It.IsAny<Guid>(), It.IsAny<Position>()))
            .ReturnsAsync(new ShotResult(ShotOutcome.Hit, null, 1, 5, false, false));
        var controller = new GameController(service.Object);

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
        var service = new Mock<IGameService>();
        service.Setup(s => s.FireShotAsync(It.IsAny<Guid>(), It.IsAny<Position>()))
            .ThrowsAsync(new GameNotFoundException(Guid.NewGuid()));
        var controller = new GameController(service.Object);

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(0, 0));

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task FireShot_OutOfBounds_ReturnsBadRequest()
    {
        var service = new Mock<IGameService>();
        service.Setup(s => s.FireShotAsync(It.IsAny<Guid>(), It.IsAny<Position>()))
            .ThrowsAsync(new ArgumentOutOfRangeException("position"));
        var controller = new GameController(service.Object);

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(99, 0));

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task FireShot_GameAlreadyWon_ReturnsConflict()
    {
        var service = new Mock<IGameService>();
        service.Setup(s => s.FireShotAsync(It.IsAny<Guid>(), It.IsAny<Position>()))
            .ThrowsAsync(new InvalidOperationException("Game is already won."));
        var controller = new GameController(service.Object);

        var result = await controller.FireShot(Guid.NewGuid(), new FireShotRequest(0, 0));

        Assert.That(result.Result, Is.InstanceOf<ConflictObjectResult>());
    }

    [Test]
    public void GetGame_ReturnsOkWithGameState()
    {
        var game = CreateTestGame();
        var service = new Mock<IGameService>();
        service.Setup(s => s.GetGame(It.IsAny<Guid>())).Returns(game);
        var controller = new GameController(service.Object);

        var result = controller.GetGame(game.Id);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var response = ok!.Value as GameStateResponse;
        Assert.That(response!.GameId, Is.EqualTo(game.Id));
        Assert.That(response.BoardSize, Is.EqualTo(game.Board.Size));
    }

    [Test]
    public void GetGame_UnknownGame_ReturnsNotFound()
    {
        var service = new Mock<IGameService>();
        service.Setup(s => s.GetGame(It.IsAny<Guid>())).Throws(new GameNotFoundException(Guid.NewGuid()));
        var controller = new GameController(service.Object);

        var result = controller.GetGame(Guid.NewGuid());

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }
}
