using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyProject.Tests;

public class AspireFixture : IAsyncLifetime
{
    public DistributedApplication App { get; private set; } = null!;
    private string _connectionString = null!;

    public async Task InitializeAsync()
    {
        using var cts = new CancellationTokenSource(
            TimeSpan.FromMinutes(8));

        var ct = cts.Token;

        var appHost =
            await DistributedApplicationTestingBuilder
                .CreateAsync<Projects.MyProject_AppHost>(ct);

        appHost.Services.AddLogging(logging =>
        {
            logging.AddConsole();
            logging.SetMinimumLevel(LogLevel.Debug);
        });

        appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });

        App = await appHost.BuildAsync(ct);
        await App.StartAsync(ct);

        await App.ResourceNotifications
            .WaitForResourceHealthyAsync("db", ct);

        _connectionString =
            await App.GetConnectionStringAsync("db")
            ?? throw new InvalidOperationException(
                "Database connection string not found");

        await using var db = CreateDbContext();

        await db.Database.EnsureCreatedAsync(ct);
    }

    public HttpClient CreateClient()
    {
        return App.CreateHttpClient("server");
    }

    public AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        return new AppDbContext(options);
    }

    public async Task DisposeAsync()
    {
        if (App is not null)
            await App.DisposeAsync();
    }
}