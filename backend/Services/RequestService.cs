using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _context;
    private readonly ILogger<RequestService> _logger;

    public RequestService(AppDbContext context, ILogger<RequestService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<RequestResponseDto>> GetAllAsync()
    {
        var requests = await _context.Requests.ToListAsync();
        return requests.Select(MapToDto).ToList();
    }

    public async Task<RequestResponseDto?> GetByIdAsync(int id)
    {
        var request = await _context.Requests.FindAsync(id);
        return request != null ? MapToDto(request) : null;
    }

    public async Task<RequestResponseDto> CreateAsync(CreateRequestDto dto)
    {
        // Генерируем номер и id
        var maxId = await _context.Requests.MaxAsync(r => (int?)r.Id) ?? 0;
        var newId = maxId + 1;

        var newRequest = new Request
        {
            Id = newId,
            Number = $"REQ-2026-{newId:D3}",
            Title = dto.Title,
            CarId = dto.CarId,
            Description = dto.Description,
            Status = "New",
            CreatedByUserId = 1, // Временно хардкод, в ЛР11 будет из токена
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };

        _context.Requests.Add(newRequest);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Request created: Id={Id}, CarId={CarId}", newRequest.Id, newRequest.CarId);
        return MapToDto(newRequest);
    }

    public async Task<bool> AssignAsync(int id, AssigneeRequestDto dto)
    {
        var request = await _context.Requests.FindAsync(id);
        if (request == null) return false;

        request.AssigneeUserId = dto.AssigneeUserId;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Request {Id} assigned to user {UserId}", id, dto.AssigneeUserId);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, StatusRequestDto dto)
    {
        var request = await _context.Requests.FindAsync(id);
        if (request == null) return false;

        // Правило: нельзя перевести в InProgress без исполнителя
        if (dto.Status == "InProgress" && request.AssigneeUserId == null)
        {
            _logger.LogWarning("Conflict: Attempt to set InProgress without assignee for Request {Id}", id);
            throw new InvalidOperationException("Нельзя перевести заявку в работу без назначенного исполнителя");
        }

        request.Status = dto.Status;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Request {Id} status changed to {Status}", id, dto.Status);
        return true;
    }

    private static RequestResponseDto MapToDto(Request request) => new()
    {
        Id = request.Id,
        Number = request.Number,
        Title = request.Title,
        Description = request.Description ?? "",
        CarId = request.CarId,
        Status = request.Status,
        AssigneeUserId = request.AssigneeUserId
    };
}