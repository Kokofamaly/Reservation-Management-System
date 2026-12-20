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
    public async Task<string> RegisterUser(RegisterDto registerDto)
    {
        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            Role = "user"
        };

        user.HashedPassword = hasher.HashPassword(user, registerDto.Password);

        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("User-{id} created account.", user.Id);

        return GenerateToken(user);
    }

    public async Task<string?> LoginUser(LoginDto loginDto)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if(user == null) return null;

        var result = hasher.VerifyHashedPassword(user, user.HashedPassword, loginDto.Password);

        if(result == PasswordVerificationResult.Failed) return null;

        logger.LogInformation("User-{id} logged in.", user.Id);

        return GenerateToken(user);

    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)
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
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        logger.LogInformation("Token for user-{id} was generated.", user.Id);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}