using backend.Dtos;

namespace backend.Services;

public interface IRequestService
{
    Task<List<RequestResponseDto>> GetAllAsync();
    Task<RequestResponseDto?> GetByIdAsync(int id);
    Task<RequestResponseDto> CreateAsync(CreateRequestDto dto);
    Task<bool> AssignAsync(int id, AssigneeRequestDto dto);
    Task<bool> ChangeStatusAsync(int id, StatusRequestDto dto);
}