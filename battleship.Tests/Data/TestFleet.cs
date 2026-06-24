using battleship.ApiService.Models;
using battleship.ApiService.Services;
using Moq;

namespace battleship.Tests.Fakes;

// A small, deterministic 2-ship fleet placed at known coordinates, so shot-resolution
// tests don't need to guess where ships end up.
public static class TestFleet
{
    public const int BoardSize = 10;

    public static IReadOnlyList<ShipSpec> Ships { get; } =
    [
        new("Skiff", 2),
        new("Tug", 1)
    ];

    public static readonly Position SkiffCellA = new(0, 0);
    public static readonly Position SkiffCellB = new(0, 1);
    public static readonly Position TugCell = new(9, 9);

    // A board with the fleet already placed at the known cells above.
    public static Board KnownBoard()
    {
        var board = new Board(BoardSize);
        board.Ships.Add(new Ship("Skiff", [SkiffCellA, SkiffCellB]));
        board.Ships.Add(new Ship("Tug", [TugCell]));
        return board;
    }

    // An IBoardService whose GenerateBoard always returns the known board above,
    // so GameService tests run against a fleet at predictable coordinates.
    public static IBoardService NewBoardService()
    {
        var boardService = new Mock<IBoardService>();
        boardService.Setup(b => b.GenerateBoard(It.IsAny<int>(), It.IsAny<IReadOnlyList<ShipSpec>>()))
            .Returns(KnownBoard);
        return boardService.Object;
    }
}
