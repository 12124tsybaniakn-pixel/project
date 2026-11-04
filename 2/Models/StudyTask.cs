using System.ComponentModel.DataAnnotations;

namespace _2.Models;

public enum TaskState
{
    NotStarted,
    InProgress,
    Completed
}

public class StudyTask
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DataType(DataType.Date)]
    public DateOnly? DueDate { get; set; }

    public TaskState Status { get; set; } = TaskState.NotStarted;

    public DateTime? CompletedAt { get; set; }

    public bool IsOverdue(DateOnly today) =>
        Status != TaskState.Completed && DueDate.HasValue && DueDate.Value < today;
}