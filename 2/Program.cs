using _2.Data;
using _2.Identity;
using _2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = ResolveContentRoot()
});

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

var configuredConnection = builder.Configuration.GetConnectionString("StudyPlanner")
                          ?? "Data Source=studyplanner.db";
var sqliteConnection = new SqliteConnectionStringBuilder(configuredConnection);
if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteConnection.DataSource);
}

builder.Services.AddDbContext<StudyPlannerContext>(options =>
    options.UseSqlite(sqliteConnection.ConnectionString));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<StudyPlannerContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ApplicationUserClaimsPrincipalFactory>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "StudyPlanner.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<StudyPlannerContext>();
    await StudyPlannerMigrations.BaselineExistingDatabaseAsync(database);
    await database.Database.MigrateAsync();
}

app.Run();

static string ResolveContentRoot()
{
    var current = new DirectoryInfo(Directory.GetCurrentDirectory());
    for (var directory = current; directory is not null; directory = directory.Parent)
    {
        if (File.Exists(Path.Combine(directory.FullName, "2.csproj")))
        {
            return directory.FullName;
        }

        var nestedProject = Path.Combine(directory.FullName, "2", "2.csproj");
        if (File.Exists(nestedProject))
        {
            return Path.GetDirectoryName(nestedProject)!;
        }
    }

    return current.FullName;
}