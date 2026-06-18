using battleship.ApiService.Configuration;
using battleship.ApiService.Persistence;
using battleship.ApiService.Randomness;
using battleship.ApiService.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

// Falls back to a local SQLite file when the Postgres database isn't reachable
var postgresConnectionString = builder.Configuration.GetConnectionString("battleshipdb");
var postgresAvailable = postgresConnectionString is not null
    && CanConnectToPostgres(postgresConnectionString, TimeSpan.FromSeconds(2));

if (postgresAvailable)
{
    builder.AddNpgsqlDbContext<GameDbContext>("battleshipdb");
}
else
{
    var sqlitePath = Path.Combine(builder.Environment.ContentRootPath, "battleship-fallback.db");
    builder.Services.AddDbContext<GameDbContext>(o => o.UseSqlite($"Data Source={sqlitePath}"));
}

var gameConfig = builder.Configuration.GetSection("GameConfig").Get<GameConfig>();
builder.Services.AddSingleton(gameConfig!);

builder.Services.AddSingleton<IRandomNumberGenerator, SystemRandomNumberGenerator>();
builder.Services.AddSingleton<IGameStore, InMemoryGameStore>();
builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();

    if (postgresAvailable)
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

app.MapControllers();

app.Run();
return;

static bool CanConnectToPostgres(string connectionString, TimeSpan timeout)
{
    try
    {
        var csb = new NpgsqlConnectionStringBuilder(connectionString) { Timeout = (int)timeout.TotalSeconds };
        using var connection = new NpgsqlConnection(csb.ConnectionString);
        connection.Open();
        return true;
    }
    catch
    {
        return false;
    }
}
