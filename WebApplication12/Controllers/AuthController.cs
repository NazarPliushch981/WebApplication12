using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using WebApplication12.Models;

namespace WebApplication12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static List<User> users = new List<User>
        {
            new User
            {
                Username = "admin",
                Password = "1234",
                Role = "Admin"
            }
        };

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (users.Any(u => u.Username == user.Username))
                return BadRequest("User already exists");

            user.Role = "User";
            users.Add(user);

            return Ok("User registered");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User user)
        {
            var foundUser = users.FirstOrDefault(u =>
                u.Username == user.Username &&
                u.Password == user.Password);

            if (foundUser == null)
                return Unauthorized("Wrong login or password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, foundUser.Username),
                new Claim(ClaimTypes.Role, foundUser.Role)
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return Ok("Login successful");
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");

            return Ok("Logout successful");
        }
    }
}