using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Dto;
using Services;
using Microsoft.AspNetCore.RateLimiting;

namespace MyProject.Server.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("LoginLimiterPolicy")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var (token, user) = await authService.LoginUser(loginDto);

            if (token == null || user == null) return Unauthorized();

            return Ok(new
            {
                token,
                user = new UserResponseDto
                {
                    Email = user.Email,
                    Name = user.Name,
                    Role = user.Role
                }
            });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var (token, user) = await authService.RegisterUser(registerDto);

            if (token == null || user == null) return Unauthorized();

            return Ok(new
            {
                token,
                user = new UserResponseDto
                {
                    Email = user.Email,
                    Name = user.Name,
                    Role = user.Role
                }
            });
        }
    }
}
