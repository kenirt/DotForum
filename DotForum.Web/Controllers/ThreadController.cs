using System.Security.Claims;
using DotForum.Application.Forums;
using DotForum.Domain.Entities;
using DotForum.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DotForum.Web.Controllers;

public class ThreadController(
    GetForumsUseCase getForums,
    GetThreadUseCase getThread,
    CreateThreadUseCase createThread
) : Controller
{
    private readonly GetForumsUseCase _getForums = getForums;
    private readonly GetThreadUseCase _getThread = getThread;
    private readonly CreateThreadUseCase _createThread = createThread;

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var thread = await _getThread.ExecuteAsync(id, HttpContext.RequestAborted);
        return thread is null ? NotFound() : View(thread);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Create(int? forumId)
    {
        return View(
            new CreateThreadViewModel
            {
                ForumId = forumId,
                AvailableForums = await GetForumListAsync(),
            }
        );
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateThreadViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(
                nameof(model.Title),
                "Tytuł wątku nie może składać się z samych spacji."
            );
        }

        if (string.IsNullOrWhiteSpace(model.Content))
        {
            ModelState.AddModelError(nameof(model.Content), "Treść wiadomości nie może być pusta.");
        }

        if (ModelState.IsValid)
        {
            var canPin = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Moderator);
            var result = await _createThread.ExecuteAsync(
                model.ForumId!.Value,
                int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                model.Title,
                model.Content,
                model.IsPinned && canPin,
                HttpContext.RequestAborted
            );

            if (result.Success)
                return RedirectToAction(nameof(Details), new { id = result.Id });

            ModelState.AddModelError(string.Empty, result.Error!);
        }

        model.AvailableForums = await GetForumListAsync();
        return View(model);
    }

    private async Task<List<SelectListItem>> GetForumListAsync()
    {
        var forums = await _getForums.ExecuteAsync(HttpContext.RequestAborted);
        return forums
            .Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Name })
            .ToList();
    }
}
