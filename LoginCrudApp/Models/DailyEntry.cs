using System.ComponentModel.DataAnnotations;

namespace LoginCrudApp.Models;

public class DailyEntry
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int Nominal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}