using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DotForum.Web.Models;

public class CreateThreadViewModel
{
    [Required(ErrorMessage = "Podaj tytuł wątku.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Tytuł musi mieć od 5 do 100 znaków.")]
    [Display(Name = "Tytuł wątku")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Wybierz forum.")]
    [Display(Name = "Forum")]
    public int? ForumId { get; set; }

    [Required(ErrorMessage = "Podaj treść wiadomości.")]
    [StringLength(
        5000,
        MinimumLength = 1,
        ErrorMessage = "Wiadomość może mieć maksymalnie 5000 znaków."
    )]
    [Display(Name = "Treść wiadomości")]
    public string Content { get; set; } = string.Empty;

    // TODO: Restrict pinning threads to administrators only once authentication is implemented.
    [Display(Name = "Przyklej wątek na górze listy")]
    public bool IsPinned { get; set; }

    public IEnumerable<SelectListItem> AvailableForums { get; set; } = [];
}
