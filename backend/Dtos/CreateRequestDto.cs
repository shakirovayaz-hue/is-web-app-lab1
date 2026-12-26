using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateRequestDto
{
    [Required]
    [MinLength(5, ErrorMessage = "Тема должна быть от 5 до 80 символов")]
    [MaxLength(80, ErrorMessage = "Тема должна быть от 5 до 80 символов")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "ID автомобиля должен быть больше 0")]
    public int CarId { get; set; }

    [Required]
    [MinLength(10, ErrorMessage = "Описание должно быть от 10 до 500 символов")]
    [MaxLength(500, ErrorMessage = "Описание должно быть от 10 до 500 символов")]
    public string Description { get; set; } = string.Empty;
}