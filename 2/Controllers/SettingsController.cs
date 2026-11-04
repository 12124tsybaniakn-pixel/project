using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _2.Controllers;

[Authorize]
public class SettingsController : Controller
{
    public IActionResult Index() => View();
}