using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.MapGet("/health", () => "healthy");
app.Run();

namespace AuthSvc.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Username == "admin" && request.Password == "Admin123!")
                return Ok(new { Token = Guid.NewGuid().ToString(), Role = "Admin", ExpiresIn = 3600 });
            return Unauthorized();
        }

        [HttpGet("validate/{token}")]
        public IActionResult ValidateToken(string token)
        {
            return Ok(new { Valid = true, Role = "Operator", UserId = 1 });
        }

        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            return Ok(new[] { "Admin", "Operator", "Manager", "Viewer" });
        }
    }

    public class LoginRequest { public string Username { get; set; } public string Password { get; set; } }
}
