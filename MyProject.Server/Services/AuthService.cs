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
    public async Task<(string? token, User? user)> RegisterUser(RegisterDto registerDto)
    {
        logger.LogInformation("Enter RegisterUser method");

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            Role = "user"
        };

        logger.LogInformation("Object User created.");
        user.HashedPassword = hasher.HashPassword(user, registerDto.Password);

        logger.LogInformation("Object user got HashedPassword");

        await dbContext.Users.AddAsync(user);

        logger.LogInformation("AddAsync method of dbContext for user was called");

        await dbContext.SaveChangesAsync();

        logger.LogInformation("User-{id} created account.", user.Id);

        var token = GenerateToken(user);

        return (token, user);
    }

    public async Task<(string? token, User? user)> LoginUser(LoginDto loginDto)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (user == null) return (null, null);

        var result = hasher.VerifyHashedPassword(user, user.HashedPassword, loginDto.Password);

        if (result == PasswordVerificationResult.Failed) return (null, null);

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
}
