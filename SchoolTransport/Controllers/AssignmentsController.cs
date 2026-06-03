using Microsoft.AspNetCore.Mvc;
using SchoolTransport.DTOs;
using SchoolTransport.Exceptions;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Controllers;

[ApiController]
[Route("api/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _service;
    public AssignmentsController(IAssignmentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true)
        => Ok(await _service.GetAllAsync(activeOnly));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var assignment = await _service.GetByIdAsync(id);
        return assignment is null ? NotFound() : Ok(assignment);
    }

    /// <summary>
    /// Assigns a bus to a route.
    /// Returns 409 Conflict if the bus or route already has an active assignment.
    /// Returns 422 if the bus is not Active or the route is inactive.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AssignmentRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            // Bus or route ID not found
            ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (ConflictException ex)
        {
            // Bus already assigned OR route already has a bus
            return Conflict(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Bus not Active, or route not active
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Ends an active assignment, freeing both the bus and the route for new assignments.
    /// Returns 409 if the assignment is already inactive.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            return await _service.DeactivateAsync(id) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
