using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskEntidades;
using TaskInterface;

[Authorize] // Requisito: Requiere autenticación JWT
[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // Helper para obtener el ID del usuario del token JWT
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out int userId))
        {
            return userId;
        }
        // Debería ser imposible si el [Authorize] funciona correctamente
        throw new UnauthorizedAccessException("User ID not found in token.");
    }

    // GET: api/Tasks?status=completed | ?status=pending (Requisito: Filtrar tareas)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks([FromQuery] string? status)
    {
        var userId = GetCurrentUserId();
        var tasks = await _taskService.GetAllAsync(userId, status);
        return Ok(tasks);
    }

    // GET: api/Tasks/metrics (Requisito: Dashboard)
    [HttpGet("metrics")]
    public async Task<ActionResult<TaskMetricsDto>> GetMetrics()
    {
        var userId = GetCurrentUserId();
        var metrics = await _taskService.GetMetricsAsync(userId);
        return Ok(metrics);
    }

    // POST: api/Tasks (Requisito: Agregar tarea)
    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask([FromBody] TaskCreateDto dto)
    {
        var userId = GetCurrentUserId();

        var task = new TaskItem
        {
            Title = dto.Title,
            UserId = userId,
            IsCompleted = false
        };

        var createdTask = await _taskService.AddAsync(task);

        return CreatedAtAction(nameof(GetTasks), new { id = createdTask.Id }, createdTask);
    }

    // PUT: api/Tasks/5/toggle (Requisito: Marcar como completada/pendiente)
    [HttpPut("{id}/toggle")]
    public async Task<IActionResult> ToggleTaskStatus(int id, [FromQuery] bool isCompleted)
    {
        var userId = GetCurrentUserId();
        var success = await _taskService.ToggleStatusAsync(id, userId, isCompleted);

        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE: api/Tasks/5 (Requisito: Eliminar tarea)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = GetCurrentUserId();
        var success = await _taskService.DeleteAsync(id, userId);

        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    // UPDATE: api/Tasks/6 (Requisito: Actualizar tarea)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();

        var success = await _taskService.UpdateAsync(id, userId, dto);

        if (!success)
        {
            return NotFound();
        }

        return NoContent(); // 204 No Content (Edición exitosa)
    }
}