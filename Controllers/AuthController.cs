using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Data;

namespace EcommerceAdminAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public AuthController(EcommerceDbContext context)
        {
            _context = context;
        }
        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(x => x.Email == request.Email && x.IsActive);

            if (user == null)
                return Unauthorized("Invalid email or password");

            // password check
            if (user.PasswordHash != request.Password)
                return Unauthorized("Invalid email or password");

            // update last login
            user.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                adminId = user.AdminId,
                fullName = user.FullName,
                email = user.Email
            });
        }
    }
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}