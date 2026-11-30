using DotForum.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DotForum.Web.Controllers;

public class ThreadController : Controller
{
    // TODO: Load forums from database once persistence is implemented.
    private static readonly List<SelectListItem> Forums =
    [
        new SelectListItem { Value = "1", Text = "Dyskusje ogólne" },
        new SelectListItem { Value = "2", Text = "Technologia" },
        new SelectListItem { Value = "3", Text = "Gry komputerowe" },
    ];

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateThreadViewModel { AvailableForums = Forums });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateThreadViewModel model)
    {
        model.AvailableForums = Forums;

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(
                nameof(model.Title),
                "Tytuł wątku nie może składać się z samych spacji."
            );
        }

        if (model.ForumId.HasValue && !Forums.Any(f => f.Value == model.ForumId.Value.ToString()))
        {
            ModelState.AddModelError(nameof(model.ForumId), "Wybierz poprawne forum.");
        }

        if (string.IsNullOrWhiteSpace(model.Content))
        {
            ModelState.AddModelError(nameof(model.Content), "Treść wiadomości nie może być pusta.");
        }

        if (ModelState.IsValid)
        {
            ViewBag.Message = "Utworzono wątek.";
            ModelState.Clear();

            return View(new CreateThreadViewModel { AvailableForums = Forums });
        }

        return View(model);
    }
}
