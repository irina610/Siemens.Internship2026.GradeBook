using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradeController : ControllerBase
{
    private readonly IGradeService _service; 
    private readonly ILogger<GradeController> _logger;

    public GradeController(IGradeService service, ILogger<GradeController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/grade called.");
        var grades = await _service.GetAllAsync();
        return Ok(grades);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/grade/{Id} called.", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid id provided: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

        var grade = await _service.GetByIdAsync(id);
        if (grade == null)
        {
            _logger.LogWarning("Grade with Id {Id} not found.", id);
            return NotFound($"Grade with Id {id} was not found.");
        }

        return Ok(grade);
    }

    // Endpoint NOU 
    // Apel: GET api/grade/passing?n=5
    [HttpGet("passing")]
    public async Task<IActionResult> GetTopPassingGrades([FromQuery] int n)
    {
        _logger.LogInformation("GET api/grade/passing?n={N} called.", n);

        if (n <= 0)
        {
            return BadRequest("N must be greater than 0.");
        }

        var grades = await _service.GetTopPassingGradesAsync(n);
        return Ok(grades);
    }
}