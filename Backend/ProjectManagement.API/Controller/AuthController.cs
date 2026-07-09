using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.API.Data;
using ProjectManagement.API.Models;

namespace ProjectManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public AuthController(ProjectDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => (u.Email == request.Email || u.Username == request.Email) && u.Password == request.Password);

                if (user != null)
                {
                    if (user.Role != "Admin")
                    {
                        return Unauthorized("Only HR can login.");
                    }

                    return Ok(new LoginResponse
                    {
                        UserId = user.UserId,
                        Name = user.FullName,
                        Email = user.Email,
                        Role = user.Role
                    });
                }

                return Unauthorized("Invalid Email or Password");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}