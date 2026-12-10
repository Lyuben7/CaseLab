using System.ComponentModel.DataAnnotations;

namespace CaseLab.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Въведи потребителско име или имейл.")]
    public string EmailOrUsername { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведи парола.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
