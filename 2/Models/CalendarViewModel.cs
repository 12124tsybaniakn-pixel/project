namespace _2.Models;

public class CalendarViewModel
{
    public int Year { get; init; }
    public int Month { get; init; }
    public DateOnly Today { get; init; }
    public IReadOnlyList<DateOnly> Days { get; init; } = [];
    public IReadOnlyDictionary<DateOnly, IReadOnlyList<StudyTask>> TasksByDate { get; init; } =
        new Dictionary<DateOnly, IReadOnlyList<StudyTask>>();

    public DateOnly FirstDay => new(Year, Month, 1);
    public DateOnly PreviousMonth => FirstDay.AddMonths(-1);
    public DateOnly NextMonth => FirstDay.AddMonths(1);
}