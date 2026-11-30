using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPM.Tourism.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace SPM.Tourism.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TourismContentController : ControllerBase
{
    // Database context
    private readonly ApplicationDbContext _dbContext;

    // Get the database context
    public TourismContentController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    // Get all stored tourism content
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Read tourism records from SQLite
        var contents = await _dbContext.TourismContents
            .AsNoTracking()
            .ToListAsync();

        return Ok(contents);
    }
    // Get stored tourism content by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        // Find the record in SQLite
        var content = await _dbContext.TourismContents
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (content == null)
        {
            return NotFound();
        }

        return Ok(content);
    }
}
