using System.Security.Claims;
using DotForum.Application.Forums;
using DotForum.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

[Authorize]
public class PostController(GetThreadUseCase getThread, CreatePostUseCase createPost) : Controller
{
    private readonly GetThreadUseCase _getThread = getThread;
    private readonly CreatePostUseCase _createPost = createPost;

    [HttpGet]
    public async Task<IActionResult> Create(int threadId)
    {
        var thread = await _getThread.ExecuteAsync(threadId, HttpContext.RequestAborted);
        if (thread is null)
            return NotFound();

        return View(new CreatePostViewModel { ThreadId = thread.Id, ThreadTitle = thread.Title });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePostViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Content))
        {
            ModelState.AddModelError(nameof(model.Content), "Treść wiadomości nie może być pusta.");
        }

        if (ModelState.IsValid)
        {
            var result = await _createPost.ExecuteAsync(
                model.ThreadId,
                int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                model.Content,
                HttpContext.RequestAborted
            );

            if (result.Success)
                return Redirect(
                    Url.Action("Details", "Thread", new { id = model.ThreadId })
                        + $"#post-{result.Id}"
                );

            ModelState.AddModelError(string.Empty, result.Error!);
        }

        return View(model);
    }
}
