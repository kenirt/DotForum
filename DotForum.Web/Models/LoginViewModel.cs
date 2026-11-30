using System.ComponentModel.DataAnnotations;

namespace DotForum.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika lub adres e-mail.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Wprowadź od 3 do 100 znaków.")]
    [Display(Name = "Nazwa użytkownika lub e-mail")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło.")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Zapamiętaj mnie")]
    public bool RememberMe { get; set; }
}
