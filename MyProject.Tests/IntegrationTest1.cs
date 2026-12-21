using Microsoft.EntityFrameworkCore;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using Data;
using Data.Models;
using Data.Models.Enums;
using Dto;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;


namespace MyProject.Tests.Tests;

public class IntegrationTest1
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(3);

    [Fact]
    public async Task GetWebResourceRootReturnsOkStatusCode()
    {
        using var cts = new CancellationTokenSource(
        TimeSpan.FromMinutes(8));
        // Arrange
        var cancellationToken = cts.Token;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MyProject_AppHost>(cancellationToken);
        appHost.Services.AddLogging(logging =>
        {
            logging.AddConsole();

            logging.SetMinimumLevel(LogLevel.Debug);

            logging.AddFilter("Aspire.", LogLevel.Debug);
            logging.AddFilter(
                appHost.Environment.ApplicationName,
                LogLevel.Debug
            );
        });
        appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });
    
        await using var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
        await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        // Используем именно HTTP endpoint, а не HTTPS.
        using var healthClient = app.CreateHttpClient("server", "http");

        // Запрашиваем Health Check напрямую.
        using var healthResponse = await healthClient.GetAsync(
            "/health",
            cancellationToken
        );

        var healthBody = await healthResponse.Content.ReadAsStringAsync(
            cancellationToken
        );

        // Если проверка не прошла, увидим настоящий HTTP-код и ответ.
        Assert.True(
            healthResponse.IsSuccessStatusCode,
            $"Health Check failed!\n" +
            $"Status: {(int)healthResponse.StatusCode}\n" +
            $"Body: {healthBody}"
        );
        
        await app.ResourceNotifications.WaitForResourceHealthyAsync("db", cancellationToken);
        // await app.ResourceNotifications.WaitForResourceHealthyAsync("server", cancellationToken);
    
        var connectionString = await app.GetConnectionStringAsync("db") ?? throw new InvalidOperationException();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connectionString).Options;

        await using var db = new AppDbContext(options);

        // await db.Database.MigrateAsync(cancellationToken);
        await db.Database.EnsureCreatedAsync(cancellationToken);
        
        var hasher = new PasswordHasher<User>();


        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        var admin = new User
        {
            Name = "AdminUser",
            Email = "admin@mail.com",
            Role = "admin"
        };

        var user = new User
        {
            Name = "RegUser",
            Email = "test@mail.com",
            Role = "user"
        };

        admin.HashedPassword = hasher.HashPassword(admin, "Password123!");
        user.HashedPassword = hasher.HashPassword(user, "Password123!");
        
        db.Users.AddRange(admin, user);
        db.Rooms.Add(room);
        await db.SaveChangesAsync();

        // Act
        using var httpClient = app.CreateHttpClient("server");

        var loginDto = new LoginDto
        {
            Email = "test@mail.com",
            Password = "Password123!"
        };

        using var loginResponse = await httpClient.PostAsync("/api/auth/login", JsonContent.Create(loginDto));
        
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);

        var startAt = DateTimeOffset.UtcNow.AddHours(3);
        var endAt = startAt.AddHours(2);


        var createBookingDto = new CreateBookingDto
        {
            RoomId = room.Id,
            StartAt = startAt,
            EndAt = endAt
        };

        using var postResponse = await httpClient.PostAsync($"/api/bookings/{room.Id}", JsonContent.Create(createBookingDto), cancellationToken);

        var errorBody = await postResponse.Content.ReadAsStringAsync();

        Assert.True(
            postResponse.StatusCode == HttpStatusCode.OK,
            $"Booking failed!\n{errorBody}"
        );
        Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);

        var dto = await postResponse.Content
            .ReadFromJsonAsync<BookingResponseDto>(
                cancellationToken: cancellationToken);

        Assert.NotNull(dto);

        Assert.Equal(room.Id, dto.RoomId);
        Assert.Equal(BookingStatus.Pending, dto.Status);

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id == dto.Id,
                cancellationToken);

        Assert.NotNull(savedBooking);

        Assert.Equal(room.Id, savedBooking.RoomId);
        Assert.Equal(BookingStatus.Pending, savedBooking.Status);
        Assert.Equal(startAt, savedBooking.StartAt);
        Assert.Equal(endAt, savedBooking.EndAt);
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
