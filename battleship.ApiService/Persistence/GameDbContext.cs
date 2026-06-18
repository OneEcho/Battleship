using Microsoft.EntityFrameworkCore;

namespace battleship.ApiService.Persistence;

public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<GameSummary> GameSummaries => Set<GameSummary>();
}
