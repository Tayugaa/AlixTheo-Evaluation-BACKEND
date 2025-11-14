using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.DataAccess;
using WebApplication.DataAccess.Models;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ReservationsDbContext _context;

    public AuthController(ReservationsDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User request)
    {
        var exists = await _context.Users.AnyAsync(x => x.Nom == request.Nom);
        if (exists) return BadRequest("User exists");

        _context.Users.Add(request);
        await _context.SaveChangesAsync();

        return Ok("User created");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] User request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Nom == request.Nom);

        if (user == null) return Unauthorized();

        if (user.Password != request.Password)
            return Unauthorized();

        return Ok(new { message = "Login success", userId = user.Id });
    }
}