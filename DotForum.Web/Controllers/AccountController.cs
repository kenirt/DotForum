using System.Security.Claims;
using DotForum.Application.Users;
using DotForum.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

public class AccountController(
    RegisterUserUseCase registerUser,
    AuthenticateUserUseCase authenticateUser
) : Controller
{
    private readonly RegisterUserUseCase _registerUser = registerUser;
    private readonly AuthenticateUserUseCase _authenticateUser = authenticateUser;

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _registerUser.ExecuteAsync(
            model.UserName,
            model.Email,
            model.Password,
            HttpContext.RequestAborted
        );
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        ViewBag.Message = "Konto zarejestrowane. Możesz się zalogować.";
        ModelState.Clear();
        return View(new RegisterViewModel());
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (string.IsNullOrWhiteSpace(model.UserNameOrEmail))
            ModelState.AddModelError(
                nameof(model.UserNameOrEmail),
                "Nazwa użytkownika lub adres e-mail nie może być pusty."
            );

        if (string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Hasło nie może być puste.");

        if (!ModelState.IsValid)
            return View(model);

        var user = await _authenticateUser.ExecuteAsync(
            model.UserNameOrEmail,
            model.Password,
            HttpContext.RequestAborted
        );
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Nieprawidłowe dane logowania.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : null,
            }
        );

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
