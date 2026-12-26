using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("requests")]
public class Request
{
    [Column("id")]
    public int Id { get; set; }

    [Column("number")]
    [MaxLength(50)]
    public string Number { get; set; } = string.Empty;

    [Column("title")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    [MaxLength(1000)]
    public string? Description { get; set; }

    [Column("car_id")]
    public int CarId { get; set; }

    [Column("status")]
    [MaxLength(50)]
    public string Status { get; set; } = "New";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("created_by_user_id")]
    public int CreatedByUserId { get; set; }

    [Column("assignee_user_id")]
    public int? AssigneeUserId { get; set; }

    // Навигационные свойства
    [ForeignKey("CarId")]
    public Car? Car { get; set; }

    [ForeignKey("CreatedByUserId")]
    public User? CreatedByUser { get; set; }

    [ForeignKey("AssigneeUserId")]
    public User? AssigneeUser { get; set; }
}