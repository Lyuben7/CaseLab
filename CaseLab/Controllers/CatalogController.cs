using CaseLab.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseLab.Controllers;

public class CatalogController : Controller
{
    private readonly AppDbContext _db;

    public CatalogController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, string? category, string? sort)
    {
        var query = _db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product => product.Name.ToLower().Contains(search.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "Всички")
        {
            query = query.Where(product => product.Category == category);
        }

        query = sort switch
        {
            "low" => query.OrderBy(product => product.Price),
            "high" => query.OrderByDescending(product => product.Price),
            _ => query.OrderBy(product => product.Id)
        };

        ViewBag.Search = search ?? string.Empty;
        ViewBag.Category = category ?? "Всички";
        ViewBag.Sort = sort ?? "default";

        ViewBag.Categories = await _db.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var products = await query.ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(string slug)
    {
        var product = await _db.Products.FirstOrDefaultAsync(item => item.Slug == slug);
        if (product is null)
        {
            return NotFound();
        }

        ViewBag.Similar = await _db.Products
            .Where(item => item.Category == product.Category && item.Id != product.Id)
            .Take(4)
            .ToListAsync();

        return View(product);
    }
}
