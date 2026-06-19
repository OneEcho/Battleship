# Battleship

A Battleship game where the backend owns all game logic: random fleet placement, shot
resolution (miss/hit/sunk), win detection, and persistence of completed-game summaries. The
frontend is a thin Blazor Server page that renders the board and fires shots via the API.

## Running it

This is a .NET Aspire solution. The easiest way to run everything (API, Postgres, frontend) is
through the AppHost:

```bash
dotnet run --project battleship.AppHost
```

This requires **Docker** running locally — Aspire provisions a Postgres container for you. Open
the printed Aspire dashboard URL to find the `webfrontend` endpoint, or just open the
`webfrontend` resource's URL directly to play.

### Running without Docker / Aspire

The API project can also be run completely standalone:

```bash
dotnet run --project battleship.ApiService
```

At startup it checks whether a `battleshipdb` Postgres connection string is configured. When the API is in
standalone mode no connection string is, so it falls back to a local SQLite file (`battleship-fallback.db`) immediately. 

When a connection string *is* configured (running via the AppHost or the published docker-compose),
the API will attempt to connect to the Postgres database with a retry policy.

The frontend (`battleship.Web`) resolves the API's address via Aspire service discovery, so it
needs to run through the AppHost — it isn't meant to be started standalone.

### Deploying to docker-compose

Since this is a .NET Aspire solution, you can use this command to build the container images and deploy the app to docker
```bash
aspire deploy --apphost battleship.AppHost -e Development
```

After running the above command, you can use `docker compose` to run the whole stack

```bash
cd battleship.AppHost/aspire-output
docker compose --env-file .env.Development up
```

## Testing

```bash
dotnet test
```

The test suite is pure unit tests against the domain/service/controller
layers, using EF Core's InMemory provider for persistence tests instead of a real database.

## Architecture

- **`battleship.ApiService/Models`** - contains the model classes that represent the core game logic
- **`battleship.ApiService/Randomness`** - `IRandomNumberGenerator` abstraction. App uses
  `Random.Shared`; tests construct seeded or fully-scripted instances.
- **`battleship.ApiService/Services`** - `GameService` orchestrates the engine: creates games,
  fires shots, and persists a `GameSummary` the moment a game is won. `IGameStore` holds active
  games **in memory** (a `ConcurrentDictionary`).
- **`battleship.ApiService/Persistence`** - `GameDbContext` + `GameSummary` entity (EF Core).
  Wired through Aspire's `AddNpgsqlDbContext` with `EnableRetryOnFailure` when a `battleshipdb`
  connection string is configured (migrations applied automatically at startup via
  `Database.Migrate()`), or SQLite (`Database.EnsureCreated()`) as a no-Docker fallback.
- **`battleship.ApiService/Controllers`** - thin HTTP adapters. `GameController` translates
  requests to `IGameService` calls and maps exceptions to status codes.
- **`battleship.Web`** - Blazor Server page. Creates a game on load, renders the board from
  `GET /games/{id}`'s public grid, fires shots via `POST /games/{id}/shots`, and colors cells from
  the response. Ship positions are never sent to the client except as `Hit`/`Sunk` on cells that
  were actually fired at.

## API

- `POST /games` - `{ boardSize?: number }` (default 10). Returns `{ gameId, boardSize }`. 400 if
  `boardSize` is too small for the fleet. Whether ships can be placed touching each other
  (including diagonally) is controlled by `GameConfig:AllowAdjacentShips` in config.
- `POST /games/{id}/shots` - `{ x, y }` (x → column, y → row). Returns
  `{ result, sunkShip, shotsFired, shipsRemaining, gameWon }`. 404 unknown game, 400 out of
  bounds, 409 if the game is already won. Firing the same cell twice is **idempotent** — it
  returns the same outcome and doesn't double-count the shot, rather than being rejected.
- `GET /games/{id}` - public state for rehydration: `{ gameId, boardSize, shotsFired,
  shipsRemaining, gameWon, grid }`. 404 if unknown.
- `GET /summaries` - completed games, sorted by fewest shots first (best score first).

## How randomness is made testable

`Board.PlaceFleet` and `Game` only ever depend on `IRandomNumberGenerator`, never on
`System.Random` directly. This lets tests control placement two different ways:

1. **Seeded** (`PlacementTests.cs`) - `new SystemRandomNumberGenerator(seed)` produces the same
   placement every time, so bounds/overlap/determinism can be asserted directly, across several
   seeds.
2. **Fully scripted** (`ShotResolutionTests.cs`, `EdgeCaseTests.cs`) - a small
   `ScriptedRandomNumberGenerator` test fake returns an exact pre-recorded sequence of values,
   forcing a tiny 2-ship fleet to known coordinates so shot-resolution (miss/hit/sunk/win) and
   edge cases (out of bounds, duplicate shot, shot after win) can be asserted against exact cells
   without needing to reverse-engineer where real placement landed.

The persistence test (`PersistenceTests.cs`) uses a third technique: two separately-constructed
`SystemRandomNumberGenerator` instances with the *same* seed produce identical placements (since
`System.Random` with a fixed seed is deterministic), so a "probe" board reveals where the real
`GameService`-created game's ships will be, without needing to expose ship positions through any
public API.

## Tradeoffs and things left out

- **Active games are in-memory only.** Restarting the API loses in-progress games (completed
  summaries are unaffected, since those are persisted).
- **Configurable board size, but not a configurable fleet.** `POST /games` accepts a custom
  `boardSize`; the fleet is always the classic 5-ship set (`Fleet.cs`). Custom fleets were
  considered a nice-to-have and intentionally not implemented.
- **No idempotency-key header on shots.** Idempotency is already achieved structurally (firing the
  same cell twice is a no-op beyond the first time), just not via an explicit client-supplied key.
- **Board size is not configurable via the front end** - Ideally, the user would be able to provide the board size
before the game starts. For simplicity, that is not implemented.
