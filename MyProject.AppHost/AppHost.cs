var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("postgres").WithPgAdmin()/*.WithVolume("postgres-volume")*/.AddDatabase("db");


var cache = builder.AddRedis("cache");

var server = builder.AddDotnetProject("server", "../MyProject.Server/MyProject.Server.csproj")
    .WithReference(cache)
    .WithReference(database)
    .WaitFor(database)
    .WaitFor(cache)
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

var notificationWorker = builder.AddDotnetProject("notification", "../MyProject.NotificationService/MyProject.NotificationService.csproj").WithReference(database).WaitFor(database);
var bookingExpire = builder.AddDotnetProject("expiration", "../BookingExpirationService/BookingExpirationService.csproj").WithReference(database).WaitFor(database);

var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(server)
    .WaitFor(server);

server.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();
