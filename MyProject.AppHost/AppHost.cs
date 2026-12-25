var builder = DistributedApplication.CreateBuilder(args);

var jwtKey = builder.AddParameter(
    "jwt-key",
    secret: true,
    value: "DevelopmentOnly-SuperSecretKey-12345678901234567890"
);

var database = builder.AddPostgres("postgres").WithPgAdmin().WithVolume("postgres-volume").AddDatabase("db");

var cache = builder.AddRedis("cache");

var server = builder.AddDotnetProject(
        "server",
        "../MyProject.Server/MyProject.Server.csproj")
    .WithReference(cache)
    .WithReference(database)
    .WithEnvironment("Jwt__Issuer", "MyProject.Tests")
    .WithEnvironment("Jwt__Audience", "MyProject.API")
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithEnvironment("Cors__AllowedOrigins__0", "http://localhost:5000")
    .WithEnvironment("Cors__AllowedOrigins__1", "http://webfrontend-myproject.dev.localhost:5000")
    .WaitFor(database)
    .WaitFor(cache)
    .WithHttpHealthCheck("/health", endpointName: "http")
    .WithExternalHttpEndpoints();

var notificationWorker = builder.AddDotnetProject("notification", "../MyProject.NotificationService/MyProject.NotificationService.csproj").WithReference(database).WaitFor(database);
var bookingExpire = builder.AddDotnetProject("expiration", "../BookingExpirationService/BookingExpirationService.csproj").WithReference(database).WaitFor(database);

var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(server)
    .WaitFor(server)
    .WithEnvironment("VITE_API_URL", server.GetEndpoint("http"))
    .WithEndpoint("http", endpoint =>
    {
        endpoint.Port = 5000;
    });

server.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();
