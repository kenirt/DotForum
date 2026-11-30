using DotForum.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

public class PostController : Controller
{
    [HttpGet]
    public IActionResult Create(int threadId)
    {
        if (threadId <= 0)
        {
            return BadRequest("Nieprawidłowy identyfikator wątku.");
        }

        var model = new CreatePostViewModel
        {
            ThreadId = threadId
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreatePostViewModel model)
    {
        if (model.ThreadId <= 0)
        {
            ModelState.AddModelError(
                nameof(model.ThreadId),
                "Nieprawidłowy identyfikator wątku.");
        }

        if (string.IsNullOrWhiteSpace(model.Content))
        {
            ModelState.AddModelError(
                nameof(model.Content),
                "Treść wiadomości nie może być pusta.");
        }

        if (ModelState.IsValid)
        {
            ViewBag.Message = "Odpowiedź została przesłana.";

            ModelState.Clear();

            return View(new CreatePostViewModel
            {
                ThreadId = model.ThreadId
            });
        }

        return View(model);
    }
}