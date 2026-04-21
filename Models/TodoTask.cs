using System.ComponentModel.DataAnnotations;

namespace TodoManager.Models;

public class TodoTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Der Titel ist erforderlich.")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public TaskStatus Status { get; set; } = TaskStatus.Open;

    [Required]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public string CreatedByUserId { get; set; } = string.Empty;

    [StringLength(200)]
    public string CreatedByName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}