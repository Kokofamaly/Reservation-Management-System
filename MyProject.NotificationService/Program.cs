using Data;
using MyProject.NotificationService;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();
builder.AddNpgsqlDbContext<AppDbContext>("db", settings => { settings.DisableRetry = true; });

var host = builder.Build();
host.Run();
