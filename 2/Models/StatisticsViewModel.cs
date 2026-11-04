namespace _2.Models;

public class StatisticsViewModel
{
    public int TotalTasks { get; init; }
    public int CompletedTasks { get; init; }
    public int InProgressTasks { get; init; }
    public int OverdueTasks { get; init; }
    public IReadOnlyList<CategoryStatistic> Categories { get; init; } = [];
    public IReadOnlyList<WeekStatistic> LastSevenDays { get; init; } = [];
    public int CompletionPercent => TotalTasks == 0 ? 0 : (int)Math.Round(CompletedTasks * 100d / TotalTasks);
}

public record CategoryStatistic(string Name, int Count);
public record WeekStatistic(string Label, int Completed);