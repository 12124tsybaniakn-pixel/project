using System.Security.Claims;
using _2.Data;
using _2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2.Controllers;

[Authorize]
public class TasksController(StudyPlannerContext database) : Controller
{
    public async Task<IActionResult> Index(string? search, string? category, string? status, string? sort)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var query = database.Tasks.AsNoTracking().Where(task => task.UserId == userId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(task => task.Title.Contains(term)
                                        || task.Description.Contains(term)
                                        || task.Category.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(task => task.Category == category);
        }

        if (Enum.TryParse<TaskState>(status, true, out var selectedState))
        {
            query = query.Where(task => task.Status == selectedState);
        }

        var ordered = sort switch
        {
            "created" => query.OrderByDescending(task => task.CreatedAt),
            "title" => query.OrderBy(task => task.Title),
            _ => query.OrderBy(task => task.DueDate ?? DateOnly.MaxValue)
                .ThenByDescending(task => task.CreatedAt)
        };

        return View(new TaskListViewModel
        {
            Tasks = await ordered.ToListAsync(),
            Categories = await database.Tasks.AsNoTracking().Where(task => task.UserId == userId)
                .Select(task => task.Category).Distinct().OrderBy(name => name).ToListAsync(),
            Search = search?.Trim() ?? string.Empty,
            Category = category ?? string.Empty,
            Status = Enum.TryParse<TaskState>(status, true, out selectedState) ? selectedState.ToString() : string.Empty,
            Sort = sort is "created" or "title" ? sort : "dueDate"
        });
    }

    [HttpGet]
    public IActionResult Create() => View("Edit", new TaskFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Edit", model);
        }

        var task = model.ToEntity();
        task.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        database.Tasks.Add(task);
        await database.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await database.Tasks.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return task is null ? NotFound() : View(ToViewModel(task));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var task = await database.Tasks.FirstOrDefaultAsync(item => item.Id == id);
        if (task is null)
        {
            return NotFound();
        }

        model.UpdateEntity(task);
        await database.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, TaskState status)
    {
        if (!Enum.IsDefined(status))
        {
            return BadRequest();
        }

        var task = await database.Tasks.FirstOrDefaultAsync(item => item.Id == id);
        if (task is null)
        {
            return NotFound();
        }

        task.Status = status;
        task.CompletedAt = status == TaskState.Completed ? DateTime.UtcNow : null;
        await database.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await database.Tasks.FirstOrDefaultAsync(item => item.Id == id);
        if (task is null)
        {
            return NotFound();
        }

        database.Tasks.Remove(task);
        await database.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static TaskFormViewModel ToViewModel(StudyTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Category = task.Category,
        DueDate = task.DueDate,
        Status = task.Status
    };
}