using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace MyProject.Server.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login()
        {
            await authService.LoginUser();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register()
        {
            await authService.RegisterUser();
        }

    }
}
