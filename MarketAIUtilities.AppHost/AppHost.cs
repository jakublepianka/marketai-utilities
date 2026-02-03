using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithDbGate()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var db = sql.AddDatabase("db");

var serviceWorker = builder.AddProject<MarketAIUtilities_Console>("worker")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
