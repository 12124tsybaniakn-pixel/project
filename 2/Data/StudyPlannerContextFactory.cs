using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace _2.Data;

public class StudyPlannerContextFactory : IDesignTimeDbContextFactory<StudyPlannerContext>
{
    public StudyPlannerContext CreateDbContext(string[] args)
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        var project = current;
        while (project is not null && !File.Exists(Path.Combine(project.FullName, "2.csproj")))
        {
            if (File.Exists(Path.Combine(project.FullName, "2", "2.csproj")))
            {
                project = new DirectoryInfo(Path.Combine(project.FullName, "2"));
                break;
            }

            project = project.Parent;
        }

        var databasePath = Path.Combine(project?.FullName ?? current.FullName, "studyplanner.db");
        var options = new DbContextOptionsBuilder<StudyPlannerContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;
        return new StudyPlannerContext(options, new HttpContextAccessor());
    }
}