namespace _2.Models;

public class DashboardViewModel
{
    public int TotalTasks { get; init; }
    public int CompletedTasks { get; init; }
    public int InProgressTasks { get; init; }
    public int OverdueTasks { get; init; }
    public IReadOnlyList<StudyTask> RecentTasks { get; init; } = [];
    public TaskFormViewModel NewTask { get; init; } = new();
}