using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using net_pc_interview_backend.Data;
using net_pc_interview_backend.Entities;

namespace net_pc_interview_backend.Controllers;

// Request model for login and register endpoints
public record LoginRequest(string Email, string Password);

// Response model returned by login and register endpoints
public record LoginResponse(string Message, bool IsSuccess, string Token);

// REST API controller handling user authentication (login, register, logout)
// Uses cookie-based sessions - no JWT tokens
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    
    // Injects the database context via dependency injection
    public AuthController(AppDbContext context)
    {
        _context = context;
    }
    
    // POST /api/auth/login
    // Verifies email and password, issues an HttpOnly session cookie on success
    // Returns 404 if user not found, 400 if password is incorrect
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
        {
            return NotFound(new LoginResponse("User not found", false, string.Empty));
        }
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) 
        {
            return BadRequest(new LoginResponse("Incorrect password", false, string.Empty));
        }
        
        var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Email) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        
        return Ok(new LoginResponse("Logged in successfully", true, string.Empty));
    }
    
    // POST /api/auth/register
    // Creates a new user account with a BCrypt-hashed password
    // Returns 400 if password is too weak or email is already registered
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || 
            request.Password.Length < 8 || 
            !request.Password.Any(char.IsUpper) || 
            !request.Password.Any(char.IsDigit) ||
            !request.Password.Any(char.IsLower))
        {
            return BadRequest(new LoginResponse("The password must be at least 8 characters long, contain uppercase and lowercase letters and numbers.", false, string.Empty));
        }
        var exists = await _context.Users.AnyAsync(u => u.Email == request.Email);
        if (exists)
        {
            return BadRequest(new LoginResponse("This email already exists", false, string.Empty));
        }

        var newUser = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Created = DateTime.UtcNow
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        return Ok(new LoginResponse("User was added", true, string.Empty));
    }

    // GET /api/auth/current-user
    //  Returns authentication status of the current session
    // Used by Blazor frontend to restore login state after page refresh (F5)
    [HttpGet("current-user")]
    public IActionResult GetCurrentUser()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Ok(new { IsAuthenticated = true, Email = User.Identity.Name });
        }
        return Ok(new { IsAuthenticated = false, Email = string.Empty });
    }
    
    // POST /api/auth/logout
    // Removes the session cookie and signs the user out
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); 
        return Ok();
    }
}