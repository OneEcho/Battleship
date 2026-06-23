using battleship.ApiService.Configuration;
using battleship.ApiService.Persistence;
using battleship.ApiService.Randomness;
using battleship.ApiService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

// Check if a postgres connection string is provided in the config, if not fall back to a sqlite db file
var postgresConnectionString = builder.Configuration.GetConnectionString("battleshipdb");

if (postgresConnectionString is not null)
{
    builder.AddNpgsqlDbContext<GameDbContext>("battleshipdb", configureDbContextOptions: options =>
        options.UseNpgsql(npgsql => npgsql.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null)));
}
else
{
    var sqlitePath = Path.Combine(builder.Environment.ContentRootPath, "battleship-fallback.db");
    builder.Services.AddDbContext<GameDbContext>(o => o.UseSqlite($"Data Source={sqlitePath}"));
}

var gameConfig = builder.Configuration.GetSection("GameConfig").Get<GameConfig>() ?? new GameConfig();
builder.Services.AddSingleton(gameConfig);

builder.Services.AddSingleton<IRandomNumberGenerator, SystemRandomNumberGenerator>();
builder.Services.AddSingleton<IGameStore, InMemoryGameStore>();
builder.Services.AddSingleton<IBoardService, BoardService>();
builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();

    if (db.Database.IsNpgsql())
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
