using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.DataAccess;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SallesController : ControllerBase
{
    private readonly ReservationsDbContext _context;

    public SallesController(ReservationsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Salles.ToListAsync());
    }
}