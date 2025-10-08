using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanOnline.Api.Data;
using PerpustakaanOnline.Api.DTOs.Auth;
using PerpustakaanOnline.Api.Helpers;
using PerpustakaanOnline.Api.Models;
using PerpustakaanOnline.Api.Services;

namespace PerpustakaanOnline.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        private readonly Microsoft.AspNetCore.Identity.IPasswordHasher<User> _hasher;
        private readonly TokenService _tokenService;
        public AuthController(AppDbContext ctx, Microsoft.AspNetCore.Identity.IPasswordHasher<User> hasher, TokenService tokenService) { _ctx = ctx; _hasher = hasher; _tokenService = tokenService; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (!req.Email.Contains("@") || !req.Email.Split('@')[1].Contains('.'))
                return BadRequest(new { message = "Email must be a valid domain (e.g. @gmail.com)" });

            if (!PasswordValidator.IsValid(req.Password))
                return BadRequest(new { message = "Password must be at least 8 characters, only alphanumeric, and contain at least one uppercase letter." });

            var existing = await _ctx.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == req.Email.ToLower());
            if (existing != null) return BadRequest(new { message = "Email already registered." });

            var user = new User { Email = req.Email };
            user.PasswordHash = _hasher.HashPassword(user, req.Password);
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
            return Ok(new { message = "Registration successful" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == req.Email.ToLower());
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });
            var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
            if (res == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed) return Unauthorized(new { message = "Invalid credentials" });
            var token = _tokenService.GenerateToken(user);
            return Ok(new { token });
        }
    }
}
