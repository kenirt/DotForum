using DotForum.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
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

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.UserNameOrEmail))
        {
            ModelState.AddModelError(
                nameof(model.UserNameOrEmail),
                "Nazwa użytkownika lub adres e-mail nie może być pusty."
            );
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Hasło nie może być puste.");
        }

        if (ModelState.IsValid)
        {
            // TODO: Authenticate user against the database and issue session cookie once persistence is implemented.
            ViewBag.Message = "Zalogowano pomyślnie.";
            ModelState.Clear();

            return View(new LoginViewModel());
        }

        return View(model);
    }
}
