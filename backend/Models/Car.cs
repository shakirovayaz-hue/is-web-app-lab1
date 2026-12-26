using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("cars")]
public class Car
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Request> Requests { get; set; } = new List<Request>();
}