using System.ComponentModel.DataAnnotations;

namespace CaseLab.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Въведи име.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 80 символа.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведи имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Избери тема.")]
    [StringLength(100)]
    [AllowedValues("Продукт и дизайн", "Съвместимост", "Друго")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Напиши съобщение.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Съобщението трябва да е поне 10 символа.")]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
