using System.Security.Claims;
using _2.Data;
using _2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2.Controllers;

[Authorize]
public class CalendarController(StudyPlannerContext database) : Controller
{
    public async Task<IActionResult> Index(int? year, int? month)
    {
        var requestedYear = year ?? DateTime.Today.Year;
        var requestedMonth = month ?? DateTime.Today.Month;
        if (requestedMonth is < 1 or > 12 || requestedYear is < 1 or > 9998)
        {
            return BadRequest();
        }

        var firstDay = new DateOnly(requestedYear, requestedMonth, 1);
        var offset = ((int)firstDay.DayOfWeek + 6) % 7;
        var days = Enumerable.Range(0, 42).Select(index => firstDay.AddDays(-offset + index)).ToList();
        var gridStart = days[0];
        var gridEnd = days[^1];
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var tasks = await database.Tasks.AsNoTracking().Where(task => task.UserId == userId)
            .Where(task => task.DueDate >= gridStart && task.DueDate <= gridEnd).ToListAsync();

        return View(new CalendarViewModel
        {
            Year = requestedYear,
            Month = requestedMonth,
            Today = DateOnly.FromDateTime(DateTime.Today),
            Days = days,
            TasksByDate = tasks.Where(task => task.DueDate.HasValue)
                .GroupBy(task => task.DueDate!.Value)
                .ToDictionary(group => group.Key, group => (IReadOnlyList<StudyTask>)group.ToList())
        });
    }
}