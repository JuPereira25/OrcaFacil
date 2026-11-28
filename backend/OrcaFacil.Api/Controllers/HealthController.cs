using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrcaFacil.Infrastructure.AppDbContext;

namespace OrcaFacil.Api.Controllers;
[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _context;

    public HealthController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        try
        {
            var databaseConnected = 
                await _context.Database.CanConnectAsync();

                if (!databaseConnected)
            {
                return StatusCode(503, new
                {
                    status = "Unhealthy",
                    database = "Disconnected"
                });
            }
            return Ok(new
            {
                status = "Healthy",
                database = "Connected"
            });
        }
        catch ( Exception)
        {
            return StatusCode(503, new
            {
                status = "Unhealthy",
                database = "Disconnected"
            });
        }
    }
}