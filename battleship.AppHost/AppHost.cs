var builder = DistributedApplication.CreateBuilder(args);

builder.AddDockerComposeEnvironment("Development");

var postgres = builder.AddPostgres("postgres").WithDataVolume();
var battleshipDb = postgres.AddDatabase("battleshipdb");

var apiService = builder.AddProject<Projects.battleship_ApiService>("apiservice")
    .WithReference(battleshipDb)
    .WaitFor(battleshipDb)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.battleship_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
