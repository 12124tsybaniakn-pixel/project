using System.ComponentModel.DataAnnotations;

namespace _2.Models;

public class TaskFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву завдання.")]
    [StringLength(100)]
    [Display(Name = "Назва завдання")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Опис")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть навчальний предмет.")]
    [StringLength(60)]
    [Display(Name = "Предмет або категорія")]
    public string Category { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Термін виконання")]
    public DateOnly? DueDate { get; set; }

    [EnumDataType(typeof(TaskState), ErrorMessage = "Оберіть коректний статус.")]
    [Display(Name = "Статус")]
    public TaskState Status { get; set; } = TaskState.NotStarted;

    public StudyTask ToEntity() => new()
    {
        Title = Title.Trim(),
        Description = Description.Trim(),
        Category = Category.Trim(),
        DueDate = DueDate,
        Status = Status,
        CompletedAt = Status == TaskState.Completed ? DateTime.UtcNow : null
    };

    public void UpdateEntity(StudyTask task)
    {
        task.Title = Title.Trim();
        task.Description = Description.Trim();
        task.Category = Category.Trim();
        task.DueDate = DueDate;
        if (task.Status != Status)
        {
            task.CompletedAt = Status == TaskState.Completed ? DateTime.UtcNow : null;
        }

        task.Status = Status;
    }
}