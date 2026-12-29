using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Data;
using Microsoft.AspNetCore.Identity;
using Data.Models;
using Services;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisDistributedCache("cache");
builder.AddRedisOutputCache("cache");


// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("LoginLimiterPolicy", 
    limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<RedisCacheService>();

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is missing");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is missing");

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role    
    };
});

builder.Services.AddAuthorizationBuilder()
.SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
.AddPolicy("AdminOnly", policy => { policy.RequireRole("admin"); });

builder.AddNpgsqlDbContext<AppDbContext>("db", settings => { settings.DisableRetry = true; });
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>(name: "db");
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddOpenApi();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

if (allowedOrigins.Length == 0 ||
    allowedOrigins.Any(string.IsNullOrWhiteSpace))
{
    throw new InvalidOperationException(
        "Cors:AllowedOrigins must contain at least one valid frontend origin.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Frontend");


// seed data: only for development and testing
if(app.Environment.IsDevelopment()){
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();
        

        if (!await db.Users.AnyAsync(u => u.Role == "admin"))
        {
            var user = new User
            {
                Name = "First Admin",
                Email = "admin@mail.com",
                Role = "admin"
            };

            user.HashedPassword = 
                scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>()
                .HashPassword(user, "Password123!");
        
            db.Users.Add(user);

            var rooms = new List<Room>()
            {
                new Room
                {
                    Name = "Peter Parker's apartment",
                    Capacity = 24,
                    Location = "Ingram Street, 20",
                    IsActive = false
                },
                new Room
                {
                    Name = "Sherlock's house",
                    Capacity = 99,
                    Location = "Baker Street, 221b",
                    IsActive = true
                },
                new Room
                {
                    Name = "Dursley's house",
                    Capacity = 15,
                    Location = "Privet Drive, 4",
                    IsActive = true
                }
                
            };


            var bookings = new List<Booking>(){
                new Booking
                {
                    RoomId = 2,
                    UserId = user.Id,
                    StartAt = DateTimeOffset.UtcNow.AddDays(1),
                    EndAt = DateTimeOffset.UtcNow.AddDays(3),
                    Status = Data.Models.Enums.BookingStatus.Confirmed,
                    CreatedAt = DateTimeOffset.UtcNow,
                    ConfirmationDeadline = DateTimeOffset.UtcNow.AddMinutes(5)
                },
                new Booking
                {
                    RoomId = 2,
                    UserId = user.Id,
                    StartAt = DateTimeOffset.UtcNow.AddDays(1),
                    EndAt = DateTimeOffset.UtcNow.AddDays(3),
                    Status = Data.Models.Enums.BookingStatus.Canceled,
                    CreatedAt = DateTimeOffset.UtcNow,
                    ConfirmationDeadline = DateTimeOffset.UtcNow.AddMinutes(5)
                },
                new Booking
                {
                    RoomId = 2,
                    UserId = user.Id,
                    StartAt = DateTimeOffset.UtcNow.AddDays(1),
                    EndAt = DateTimeOffset.UtcNow.AddDays(3),
                    Status = Data.Models.Enums.BookingStatus.Expired,
                    CreatedAt = DateTimeOffset.UtcNow,
                    ConfirmationDeadline = DateTimeOffset.UtcNow.AddMinutes(5)
                },
                
            };

            db.AddRange(rooms);
            db.AddRange(bookings);
            await db.SaveChangesAsync();
        }
    }
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseOutputCache();

app.MapControllers();
app.MapDefaultEndpoints();

app.UseFileServer();

app.Run();
