using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Data;
using Data.Models;
using Data.Models.Enums;
using Dto;
using Grpc.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MyProject.Tests.Tests;

public class IntegrationTest1 : IClassFixture<AspireFixture>
{
    private readonly AspireFixture _fixture;

    public IntegrationTest1(AspireFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateBooking_ReturnsPendingBooking()
    {
        // Arrange
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        // Login
        var loginDto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            loginDto);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);

        // Act
        var startAt = DateTimeOffset.UtcNow.AddHours(3);
        var endAt = startAt.AddHours(2);

        var bookingDto = new CreateBookingDto
        {
            RoomId = room.Id,
            StartAt = startAt,
            EndAt = endAt
        };

        var response = await client.PostAsJsonAsync(
            $"/api/bookings/{room.Id}",
            bookingDto);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Booking failed: {responseBody}");

        var booking = await response.Content
            .ReadFromJsonAsync<BookingResponseDto>();

        // Assert
        Assert.NotNull(booking);
        Assert.Equal(room.Id, booking.RoomId);
        Assert.Equal(BookingStatus.Pending, booking.Status);

        var savedBooking = await db.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == booking.Id);

        Assert.NotNull(savedBooking);
        Assert.Equal(room.Id, savedBooking.RoomId);
        Assert.Equal(BookingStatus.Pending, savedBooking.Status);
        Assert.Equal(startAt, savedBooking.StartAt);
        Assert.Equal(endAt, savedBooking.EndAt);
    }

    [Fact]
    public async Task CreateAndConfirmBooking_ReturnsConfirmedBooking()
    {

        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        // Login
        var loginDto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            loginDto);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);

        // Act
        var startAt = DateTimeOffset.UtcNow.AddHours(3);
        var endAt = startAt.AddHours(2);

        var bookingDto = new CreateBookingDto
        {
            RoomId = room.Id,
            StartAt = startAt,
            EndAt = endAt
        };

        var response = await client.PostAsJsonAsync(
            $"/api/bookings/{room.Id}",
            bookingDto);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Booking failed: {responseBody}");

        var booking = await response.Content
            .ReadFromJsonAsync<BookingResponseDto>();
        
        var confirmResponse = await client.PatchAsync($"/api/bookings/{booking.Id}/confirm", null);

        Assert.Equal(HttpStatusCode.NoContent, confirmResponse.StatusCode);

        var bookingStatus = (await db.Bookings.FindAsync(booking.Id))?.Status;

        Assert.Equal(BookingStatus.Confirmed, bookingStatus);
    }

    [Fact]
    public async Task CreateAndCancelBooking_ReturnCancelledBooking()
    {
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        // Login
        var loginDto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            loginDto);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);

        // Act
        var startAt = DateTimeOffset.UtcNow.AddHours(3);
        var endAt = startAt.AddHours(2);

        var bookingDto = new CreateBookingDto
        {
            RoomId = room.Id,
            StartAt = startAt,
            EndAt = endAt
        };

        var response = await client.PostAsJsonAsync(
            $"/api/bookings/{room.Id}",
            bookingDto);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Booking failed: {responseBody}");

        var booking = await response.Content
            .ReadFromJsonAsync<BookingResponseDto>();

        var cancelResponse = await client.PatchAsync($"/api/bookings/{booking.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.NoContent, cancelResponse.StatusCode);

        var bookingStatus = (await db.Bookings.FindAsync(booking.Id))?.Status;

        Assert.Equal(BookingStatus.Canceled, bookingStatus);
    }

    [Fact]
    public async Task PendingBooking_ExpiresAfterConfirmationTimeout()
    {
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        var booking = new Booking
        {
            RoomId = room.Id,
            Room = room,
            UserId = user.Id,
            User = user,
            Status = BookingStatus.Pending,
            StartAt = DateTimeOffset.UtcNow.AddDays(1),
            EndAt = DateTimeOffset.UtcNow.AddDays(3),
            CreatedAt = DateTimeOffset.UtcNow,
            ConfirmationDeadline = DateTimeOffset.UtcNow.AddMinutes(2)
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        await Task.Delay(TimeSpan.FromSeconds(180)); 

        var bookingStatus = await db.Bookings
            .AsNoTracking()
            .Where(x => x.Id == booking.Id)
            .Select(x => x.Status)
            .SingleAsync();

        Assert.Equal(BookingStatus.Expired, bookingStatus);
        
    }

    [Fact]
    public async Task ConfirmExpiredBooking_DoesNotChangeStatus()
    {
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        var createdAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(5);
        var booking = new Booking
        {
            RoomId = room.Id,
            Room = room,
            UserId = user.Id,
            User = user,
            Status = BookingStatus.Expired,
            StartAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(3),
            EndAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(1),
            CreatedAt = createdAt,
            ConfirmationDeadline = createdAt.AddMinutes(5)
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        // Login
        var loginDto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            loginDto);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);

        var response = await client.PostAsync(
            $"/api/bookings/{booking.Id}",
            null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookingStatus = (await db.Bookings.FindAsync(booking.Id))?.Status;

        Assert.Equal(BookingStatus.Expired, bookingStatus);
    }

    [Fact]
    public async Task ConfirmCancelledBooking_NotChangingBookingStatus()
    {
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        var user = new User
        {
            Name = "TestUser",
            Email = $"test-{Guid.NewGuid():N}@mail.com",
            Role = "user"
        };

        user.HashedPassword =
            new PasswordHasher<User>()
                .HashPassword(user, "Password123!");

        var room = new Room
        {
            Name = "Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.Add(user);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        var createdAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(5);
        var booking = new Booking
        {
            RoomId = room.Id,
            Room = room,
            UserId = user.Id,
            User = user,
            Status = BookingStatus.Canceled,
            StartAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(3),
            EndAt = DateTimeOffset.UtcNow - TimeSpan.FromDays(1),
            CreatedAt = createdAt,
            ConfirmationDeadline = createdAt.AddMinutes(5)
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        // Login
        var loginDto = new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            loginDto);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var token = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);

        var response = await client.PostAsync(
            $"/api/bookings/{booking.Id}",
            null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookingStatus = (await db.Bookings.FindAsync(booking.Id))?.Status;

        Assert.Equal(BookingStatus.Canceled, bookingStatus);
    }

    [Fact]
    public async Task CreateBooking_WhenTimeSlotOverlapsExistingBooking_ReturnsStatusCode409()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateRoom_AsRegularUser_ReturnsStatusCode403()
    {
        // Given

        // When
    
        // Then
    }

    [Fact]
    public async Task AdminCreatesRoom_ReturnsCreatedRoom()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateBooking_WithPastStartTime_ReturnsStatusCode400()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateRoom_WithoutJwt_ReturnsStatusCode401()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateBooking_ForNonexistentRoom_ReturnsStatusCode404()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateBooking_ForInactiveRoom_ReturnsStatusCode400()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        // Given
    
        // When
    
        // Then
    }

    [Fact]
    public async Task CreateBooking_ParallelRequests_OnlyOneBookingIsCreated()
    {
        // Arrange
        await using var db = _fixture.CreateDbContext();
        using var client = _fixture.CreateClient();

        const int requestCount = 10;
        const string password = "Password123!";

        var hasher = new PasswordHasher<User>();

        var users = Enumerable.Range(0, requestCount)
            .Select(i =>
            {
                var user = new User
                {
                    Name = $"TestUser{i}",
                    Email = $"parallel-{Guid.NewGuid():N}@mail.com",
                    Role = "user"
                };

                user.HashedPassword =
                    hasher.HashPassword(user, password);

                return user;
            })
            .ToList();

        var room = new Room
        {
            Name = "Parallel Test Room",
            Location = "Somewhere",
            Capacity = 10,
            IsActive = true
        };

        db.Users.AddRange(users);
        db.Rooms.Add(room);

        await db.SaveChangesAsync();

        // Получаем JWT для каждого пользователя
        var tokens = new List<string>();

        foreach (var user in users)
        {
            var loginResponse = await client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginDto
                {
                    Email = user.Email,
                    Password = password
                });

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var login = await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

            Assert.NotNull(login);
            tokens.Add(login.Token);
        }

        var startAt = DateTimeOffset.UtcNow.AddHours(3);
        var endAt = startAt.AddHours(2);

        var bookingDto = new CreateBookingDto
        {
            RoomId = room.Id,
            StartAt = startAt,
            EndAt = endAt
        };

        // Барьер: все запросы стартуют после его открытия
        var startGate = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var tasks = tokens.Select(async token =>
        {
            await startGate.Task;

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"/api/bookings/{room.Id}")
            {
                Content = JsonContent.Create(bookingDto)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return await client.SendAsync(request);
        }).ToArray();

        // Act
        startGate.SetResult(true);

        var responses = await Task.WhenAll(tasks);

        try
        {
            // Assert: один запрос успешный, остальные получили конфликт
            var successCount = responses.Count(
                r => r.StatusCode == HttpStatusCode.OK);

            var conflictCount = responses.Count(
                r => r.StatusCode == HttpStatusCode.Conflict);

            Assert.True(
                successCount == 1 && conflictCount == 9,
                $"Expected 1 successful request and 9 conflicts. " +
                $"Actual statuses: {string.Join(", ", responses.Select(r => r.StatusCode))}");

            // Проверяем реальное количество записей в PostgreSQL
            await using var verifyDb = _fixture.CreateDbContext();

            var bookingCount = await verifyDb.Bookings
                .AsNoTracking()
                .CountAsync(b =>
                    b.RoomId == room.Id &&
                    b.StartAt == startAt &&
                    b.EndAt == endAt);

            Assert.Equal(1, bookingCount);
        }
        finally
        {
            foreach (var response in responses)
                response.Dispose();
        }
    }

    // [Fact]
    // public async Task TestName()
    // {
    //     // Given
    
    //     // When
    
    //     // Then
    // }
    

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }
}