using System.Diagnostics;
using DotForum.Application.Forums;
using DotForum.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotForum.Web.Controllers;

public class HomeController(GetForumsUseCase getForums) : Controller
{
    private readonly GetForumsUseCase _getForums = getForums;

    public async Task<IActionResult> Index()
    {
        return View(await _getForums.ExecuteAsync(HttpContext.RequestAborted));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
