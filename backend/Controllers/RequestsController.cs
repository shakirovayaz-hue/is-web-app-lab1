using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;
    private readonly ILogger<RequestsController> _logger;

    public RequestsController(IRequestService service, ILogger<RequestsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<RequestResponseDto>>> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RequestResponseDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null) return NotFound(new { message = "Заявка не найдена" });
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<RequestResponseDto>> Create([FromBody] CreateRequestDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create request failed for CarId {CarId}", dto.CarId);
            return Problem(statusCode: 500, title: "Внутренняя ошибка сервера при создании");
        }
    }

    [HttpPatch("{id}/assignee")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssigneeRequestDto dto)
    {
        var success = await _service.AssignAsync(id, dto);
        if (!success) return NotFound(new { message = "Заявка не найдена" });
        
        return Ok(new { message = "Исполнитель назначен" });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] StatusRequestDto dto)
    {
        try
        {
            var success = await _service.ChangeStatusAsync(id, dto);
            if (!success) return NotFound(new { message = "Заявка не найдена" });
            
            return Ok(new { message = "Статус изменен" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex.Message + " for Id {Id}", id);
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Change status failed for Id {Id}", id);
            return Problem(statusCode: 500, title: "Внутренняя ошибка сервера");
        }
    }
}