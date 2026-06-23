namespace battleship.ApiService.Models;

public static class Fleet
{
    public static IReadOnlyList<ShipSpec> GetFleetSpec(string? fleetName)
    {
        return fleetName switch
        {
            "classic" => Fleet.Classic(),
            _ => Fleet.Classic()
        };
    }
    
    public static IReadOnlyList<ShipSpec> Classic() =>
    [
        new("Carrier", 5),
        new("Battleship", 4),
        new("Cruiser", 3),
        new("Submarine", 3),
        new("Destroyer", 2)
    ];
}
