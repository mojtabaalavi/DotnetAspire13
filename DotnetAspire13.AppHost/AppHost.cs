var builder = DistributedApplication.CreateBuilder(args);

builder.AddDockerComposeEnvironment("env");

var cache = builder.AddRedis("cache")
    .WithRedisInsight();

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume(isReadOnly: false);

builder
    .AddProject<Projects.Products_Api>("products-api")
    .WithExternalHttpEndpoints()
    .WithReference(cache)
    .WithReference(postgres);

builder.Build().Run();
