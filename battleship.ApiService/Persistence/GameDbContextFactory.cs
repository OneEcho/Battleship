using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace battleship.ApiService.Persistence;

// `dotnet ef migrations add` builds a GameDbContext outside of any running host, so it
// can't go through Program.cs's normal Aspire-injected connection string. This factory
// is the fallback EF's tooling looks for instead — it's only ever used by the EF Core
// CLI, never by the running app.
public class GameDbContextFactory : IDesignTimeDbContextFactory<GameDbContext>
{
    public GameDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseNpgsql("Host=localhost;Database=battleshipdb;Username=postgres;Password=postgres")
            .Options;

        return new GameDbContext(options);
    }
}
