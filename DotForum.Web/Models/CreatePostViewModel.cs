using System.ComponentModel.DataAnnotations;

namespace DotForum.Web.Models;

public class CreatePostViewModel
{
    [Required]
    public int ThreadId { get; set; }

    [Required(ErrorMessage = "Podaj treść wiadomości.")]
    [StringLength(
        5000,
        MinimumLength = 1,
        ErrorMessage = "Wiadomość nie może przekraczać 5000 znaków."
    )]
    [Display(Name = "Treść")]
    public string Content { get; set; } = string.Empty;

    public string ThreadTitle { get; set; } = string.Empty;
}
