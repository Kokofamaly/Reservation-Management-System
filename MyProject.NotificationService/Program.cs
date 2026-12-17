using MyProject.Data;
using MyProject.NotificationService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.AddNpgsqlDbContext<AppDbContext>("db");

var host = builder.Build();
host.Run();
