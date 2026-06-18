using battleship.ApiService.Models;

namespace battleship.Tests.Fakes;

// A small, deterministic 2-ship fleet paired with the exact scripted RNG values
// that place it at known coordinates, so shot-resolution tests don't need to
// guess where ships end up.
public static class TestFleet
{
    public const int BoardSize = 10;

    public static IReadOnlyList<ShipSpec> Ships { get; } =
    [
        new ShipSpec("Skiff", 2),
        new ShipSpec("Tug", 1)
    ];

    public static readonly Position SkiffCellA = new(0, 0);
    public static readonly Position SkiffCellB = new(0, 1);
    public static readonly Position TugCell = new(9, 9);

    // Board.PlaceFleet places ships longest-first (Skiff, then Tug), asking the
    // RNG for [orientation, startRow, startCol] per ship: Skiff lands horizontal
    // at (0,0)-(0,1), Tug lands at (9,9).
    public static ScriptedRandomNumberGenerator Rng() => new([
        0, 0, 0,
        0, 9, 9
    ]);
}
