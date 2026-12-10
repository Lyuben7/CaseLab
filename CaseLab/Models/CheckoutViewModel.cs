using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace CaseLab.Models;
public class CheckoutViewModel
{
    [Required, StringLength(100)]
    public string CustomerName { get; set; } = "";
    [Required, EmailAddress, StringLength(120)]
    public string CustomerEmail { get; set; } = "";
    [Required, StringLength(20)]
    public string Phone { get; set; } = "";
    [Required, StringLength(200)]
    public string Address { get; set; } = "";
    [Required, StringLength(80)]
    public string City { get; set; } = "";
    public List<CartItem> Items { get; set; } = new();
    public decimal Total { get; set; }
}
