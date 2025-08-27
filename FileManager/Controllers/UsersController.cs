using FileManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace FileManager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public UsersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            // Here you would add your logic to call the stored procedure
            // to register the user.
            // You can get the connection string like this:
            // var connectionString = _configuration.GetConnectionString("DefaultConnection");

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            // Here you would add your logic to call the stored procedure
            // to authenticate the user.
            // You can get the connection string like this:
            // var connectionString = _configuration.GetConnectionString("DefaultConnection");

            // Dummy logic for now
            if (loginRequest.Email == "test@test.com" && loginRequest.Password == "password")
            {
                return Ok(new { message = "Login successful" });
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }
    }

    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
