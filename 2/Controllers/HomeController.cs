using System.Diagnostics;
using System.Security.Claims;
using _2.Data;
using _2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2.Controllers;

[Authorize]
public class HomeController(StudyPlannerContext database) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var tasks = await database.Tasks.AsNoTracking().Where(task => task.UserId == userId).ToListAsync();
        return View(BuildDashboard(tasks));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskFormViewModel newTask)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!ModelState.IsValid)
        {
            var tasks = await database.Tasks.AsNoTracking().Where(task => task.UserId == userId).ToListAsync();
            return View("Index", BuildDashboard(tasks, newTask));
        }

        var task = newTask.ToEntity();
        task.UserId = userId;
        database.Tasks.Add(task);
        await database.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    private static DashboardViewModel BuildDashboard(IReadOnlyCollection<StudyTask> tasks, TaskFormViewModel? newTask = null)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return new DashboardViewModel
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(task => task.Status == TaskState.Completed),
            InProgressTasks = tasks.Count(task => task.Status == TaskState.InProgress),
            OverdueTasks = tasks.Count(task => task.IsOverdue(today)),
            RecentTasks = tasks.OrderBy(task => task.DueDate ?? DateOnly.MaxValue)
                .ThenByDescending(task => task.CreatedAt).Take(5).ToList(),
            NewTask = newTask ?? new TaskFormViewModel()
        };
    }
}
