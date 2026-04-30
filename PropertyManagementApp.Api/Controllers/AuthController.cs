using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropertyManagementApp.Api.Data;
using PropertyManagementApp.Api.Models;
using PropertyManagementApp.Shared.DTOs;
using System.Globalization;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtTokenService _jwt;

    public AuthController(AppDbContext context, JwtTokenService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    [Authorize]
    [HttpGet("secure-test")]
    public IActionResult SecureTest()
    {
        return Ok("Authenticated successfully");
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult Register(string username, string password, string role)
    {
        if (_context.Users.Any(u => u.Username == username))
        {
            return BadRequest("User already exists");
        }

        // Normalize role to lowercase (consistent system-wide)
        var normalizedRole = role?.Trim().ToLowerInvariant();

        string passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(password, 13);

        var user = new User
        {
            Username = username,
            PasswordHash = passwordHash,
            Role = normalizedRole
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok("User registered successfully.");
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequestDTO request)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Username == request.Username);

        if (user == null)
            return Unauthorized("Invalid credentials.");

        bool isValid = BCrypt.Net.BCrypt.EnhancedVerify(
            request.Password,
            user.PasswordHash);

        if (!isValid)
            return Unauthorized("Invalid credentials.");

        // Ensure role is normalized even if DB has old inconsistent data
        user.Role = user.Role?.Trim().ToLowerInvariant();

        return Ok(new
        {
            token = _jwt.CreateToken(user),
            user.Id,
            user.Username,
            Role = user.Role,
            user.TenantId
        });
    }
}