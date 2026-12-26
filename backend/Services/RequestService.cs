using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly List<Request> _requests = new();
    private int _nextId = 1;
    private readonly ILogger<RequestService> _logger;

    public RequestService(ILogger<RequestService> logger)
    {
        _logger = logger;
    }

    public Task<List<RequestResponseDto>> GetAllAsync()
    {
        var result = _requests.Select(MapToDto).ToList();
        return Task.FromResult(result);
    }

    public Task<RequestResponseDto?> GetByIdAsync(int id)
    {
        var request = _requests.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(request != null ? MapToDto(request) : null);
    }

    public Task<RequestResponseDto> CreateAsync(CreateRequestDto dto)
    {
        var newRequest = new Request
        {
            Id = _nextId++,
            Number = $"REQ-2026-{_nextId:D3}", 
            Title = dto.Title,
            CarId = dto.CarId,
            Description = dto.Description,
            Status = "New", 
            AssigneeUserId = null
        };

        _requests.Add(newRequest);
        _logger.LogInformation("Request created: Id={Id}, CarId={CarId}", newRequest.Id, newRequest.CarId);
        return Task.FromResult(MapToDto(newRequest));
    }

    public Task<bool> AssignAsync(int id, AssigneeRequestDto dto)
    {
        var request = _requests.FirstOrDefault(r => r.Id == id);
        if (request == null) return Task.FromResult(false);

        request.AssigneeUserId = dto.AssigneeUserId;
        _logger.LogInformation("Request {Id} assigned to user {UserId}", id, dto.AssigneeUserId);
        return Task.FromResult(true);
    }

    public Task<bool> ChangeStatusAsync(int id, StatusRequestDto dto)
    {
        var request = _requests.FirstOrDefault(r => r.Id == id);
        if (request == null) return Task.FromResult(false);

        if (dto.Status == "InProgress" && request.AssigneeUserId == null)
        {
            _logger.LogWarning("Conflict: Attempt to set InProgress without assignee for Request {Id}", id);
            throw new InvalidOperationException("Нельзя перевести заявку в работу без назначенного исполнителя");
        }

        request.Status = dto.Status;
        _logger.LogInformation("Request {Id} status changed to {Status}", id, dto.Status);
        return Task.FromResult(true);
    }

    private static RequestResponseDto MapToDto(Request request) => new()
    {
        Id = request.Id,
        Number = request.Number,
        Title = request.Title,
        Description = request.Description,
        CarId = request.CarId,
        Status = request.Status,
        AssigneeUserId = request.AssigneeUserId
    };
}