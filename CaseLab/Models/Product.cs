using System.ComponentModel.DataAnnotations;

namespace CaseLab.Models;

public class Product
{
    public int Id { get; set; }
    [MaxLength(80)]
    public string Slug { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    [MaxLength(60)]
    public string Color { get; set; } = string.Empty;
    [MaxLength(60)]
    public string Material { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Image { get; set; } = string.Empty;
    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string Details { get; set; } = string.Empty;
}
