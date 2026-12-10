using System.ComponentModel.DataAnnotations;

namespace CaseLab.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Въведи потребителско име.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Потребителското име трябва да е между 3 и 50 символа.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведи имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведи парола.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне 6 символа.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Потвърди паролата.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролите не съвпадат.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
