using System.Security.Claims;
using _2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _2.Data;

public class StudyPlannerContext(
    DbContextOptions<StudyPlannerContext> options,
    IHttpContextAccessor httpContextAccessor)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<StudyTask> Tasks => Set<StudyTask>();

    private string? CurrentUserId =>
        httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<StudyTask>().Property(task => task.Status).HasConversion<string>();
        modelBuilder.Entity<StudyTask>()
            .HasOne(task => task.User)
            .WithMany(user => user.Tasks)
            .HasForeignKey(task => task.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<StudyTask>().HasQueryFilter(task => task.UserId == CurrentUserId);
    }
}