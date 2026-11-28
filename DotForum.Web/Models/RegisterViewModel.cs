
using System.ComponentModel.DataAnnotations;

namespace DotForum.Web.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika.")]
    [StringLength(30, MinimumLength = 3,
        ErrorMessage = "Nazwa musi mieć od 3 do 30 znaków.")]
    [Display(Name = "Nazwa użytkownika")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Niepoprawny adres e-mail.")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Hasło musi mieć co najmniej 8 znaków.")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Potwierdź hasło.")]
    [DataType(DataType.Password)]
    [Compare("Password",
        ErrorMessage = "Hasła muszą być identyczne.")]
    [Display(Name = "Potwierdź hasło")]
    public string ConfirmPassword { get; set; } = string.Empty;
}