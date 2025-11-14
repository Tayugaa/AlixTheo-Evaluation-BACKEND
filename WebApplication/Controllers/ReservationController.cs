using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.DataAccess;
using WebApplication.DataAccess.Models;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly ReservationsDbContext _context;

    public ReservationController(ReservationsDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Reservation request)
    {
        _context.Reservations.Add(request);
        await _context.SaveChangesAsync();

        return Ok(request);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _context.Reservations.FindAsync(id);
        if (res == null) return NotFound();

        _context.Reservations.Remove(res);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("user/{id}")]
    public async Task<IActionResult> GetForUser(int id)
    {
        var list = await _context.Reservations
            .Where(x => x.UserId == id)
            .ToListAsync();

        return Ok(list);
    }
}