using DotForum.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            ViewBag.Message = "Konto zarejestrowane.";
            ModelState.Clear();
            return View(new RegisterViewModel());
        }

        return View(model);
    }
}
