using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Data.Models;
using Dto;
using Data;

namespace Services;

public class AuthService(ILogger<AuthService> logger, AppDbContext dbContext, IPasswordHasher<User> hasher, IConfiguration configuration)
{
    private const string _nullUserPasswordHash = 
    "AQAAAAIAAYagAAAAEDls1zJhT4SFLpabcSs3ezg8y3HVNBkTiWXW61rAkXRa82+kyFe86rhOoBSwbbX5/A==";
    public async Task<(string? token, User? user)> RegisterUser(RegisterDto registerDto)
    {        
        logger.LogDebug("Enter RegisterUser method");
        registerDto.Email = NormalizeEmail(registerDto.Email);

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            Role = "user"
        };

        logger.LogDebug("Object User created.");
        user.HashedPassword = hasher.HashPassword(user, registerDto.Password);
        logger.LogDebug("Object user got HashedPassword");
        
        await dbContext.Users.AddAsync(user);
        logger.LogDebug("AddAsync method of dbContext for user was called");

        try
        {
            await dbContext.SaveChangesAsync(); 
        }
        catch (DbUpdateException ex)
        {
            logger.LogWarning(ex, "Failed to register user. User already exists.");
            return (null, null);
        }
        logger.LogInformation("User-{id} created account.", user.Id);

        var token = GenerateToken(user);

        return (token, user);
    }

    public async Task<(string? token, User? user)> LoginUser(LoginDto loginDto)
    {
        loginDto.Email = NormalizeEmail(loginDto.Email);

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        var hashedPassword = user?.HashedPassword ?? _nullUserPasswordHash;
        var userToVerify = user ?? new User();

        var result = hasher.VerifyHashedPassword(userToVerify, hashedPassword, loginDto.Password);

        if (user == null || result == PasswordVerificationResult.Failed) return (null, null);

        logger.LogInformation("User-{id} logged in.", user.Id);

        var token = GenerateToken(user);

        return (token, user);
    }

    private string GenerateToken(User user)
    {
        var jwtIssuer = configuration["Jwt:Issuer"]
        ?? throw new InvalidOperationException("Jwt:Issuer is missing");

        var jwtAudience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience is missing");

        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is missing");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        logger.LogInformation("Token for user-{id} was generated.", user.Id);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string NormalizeEmail(string email) =>
    email.Trim().ToLowerInvariant();
}
