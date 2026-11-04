namespace _2.Models;

public class TaskListViewModel
{
    public IReadOnlyList<StudyTask> Tasks { get; init; } = [];
    public IReadOnlyList<string> Categories { get; init; } = [];
    public string Search { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Sort { get; init; } = "dueDate";
}