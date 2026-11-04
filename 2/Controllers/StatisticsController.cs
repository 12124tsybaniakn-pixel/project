using System.Security.Claims;
using _2.Data;
using _2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2.Controllers;

[Authorize]
public class StatisticsController(StudyPlannerContext database) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var tasks = await database.Tasks.AsNoTracking().Where(task => task.UserId == userId).ToListAsync();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var weekStart = today.AddDays(-6);
        return View(new StatisticsViewModel
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(task => task.Status == TaskState.Completed),
            InProgressTasks = tasks.Count(task => task.Status == TaskState.InProgress),
            OverdueTasks = tasks.Count(task => task.IsOverdue(today)),
            Categories = tasks.GroupBy(task => task.Category)
                .Select(group => new CategoryStatistic(group.Key, group.Count()))
                .OrderByDescending(item => item.Count).ToList(),
            LastSevenDays = Enumerable.Range(0, 7).Select(offset =>
            {
                var day = weekStart.AddDays(offset);
                var count = tasks.Count(task => task.CompletedAt.HasValue
                                                && DateOnly.FromDateTime(task.CompletedAt.Value) == day);
                return new WeekStatistic(day.ToString("ddd"), count);
            }).ToList()
        });
    }
}