using _2.Data;
using _2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2.Controllers;

[Authorize]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    StudyPlannerContext database) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            ClearPasswords(model);
            return View(model);
        }

        var user = new ApplicationUser
        {
            DisplayName = model.DisplayName.Trim(),
            UserName = model.Email.Trim(),
            Email = model.Email.Trim()
        };

        await using var transaction = await database.Database.BeginTransactionAsync();
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            ClearPasswords(model);
            return View(model);
        }

        await database.Tasks.IgnoreQueryFilters()
            .Where(task => task.UserId == ApplicationUser.LegacyTaskOwnerId)
            .ExecuteUpdateAsync(update => update.SetProperty(task => task.UserId, user.Id));

        await transaction.CommitAsync();
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            model.Password = string.Empty;
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email.Trim(),
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        model.Password = string.Empty;
        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Забагато невдалих спроб. Спробуйте увійти пізніше.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Неправильна електронна пошта або пароль.");
        }

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ClearPasswords(model);
            return View(model);
        }

        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            AddPasswordErrors(result);
            ClearPasswords(model);
            return View(model);
        }

        await signInManager.RefreshSignInAsync(user);
        TempData["StatusMessage"] = "Пароль успішно змінено.";
        return RedirectToAction(nameof(ChangePassword));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var key = error.Code.Contains("Email", StringComparison.OrdinalIgnoreCase)
                ? nameof(RegisterViewModel.Email)
                : error.Code.Contains("Password", StringComparison.OrdinalIgnoreCase)
                    ? nameof(RegisterViewModel.Password)
                    : string.Empty;
            ModelState.AddModelError(key, error.Description);
        }
    }

    private void AddPasswordErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var key = error.Code == "PasswordMismatch"
                ? string.Empty
                : nameof(ChangePasswordViewModel.NewPassword);
            ModelState.AddModelError(key, error.Description);
        }
    }

    private static void ClearPasswords(RegisterViewModel model)
    {
        model.Password = string.Empty;
        model.ConfirmPassword = string.Empty;
    }

    private static void ClearPasswords(ChangePasswordViewModel model)
    {
        model.CurrentPassword = string.Empty;
        model.NewPassword = string.Empty;
        model.ConfirmPassword = string.Empty;
    }
}
