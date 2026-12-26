namespace backend.Dtos;

public class RequestResponseDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CarId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? AssigneeUserId { get; set; }
}