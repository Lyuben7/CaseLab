using CaseLab.Data;
using CaseLab.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseLab.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    private bool IsAdmin() =>
        User.Identity?.IsAuthenticated == true &&
        User.FindFirst("IsAdmin")?.Value == "True";

    // GET /Admin
    public async Task<IActionResult> Index()
    {
        if (!IsAdmin()) return Forbid();
        ViewBag.ProductCount = await _db.Products.CountAsync();
        ViewBag.UserCount = await _db.Users.CountAsync();
        ViewBag.MessageCount = await _db.ContactMessages.CountAsync();
        ViewBag.OrderCount = await _db.Orders.CountAsync();
        return View();
    }

    // GET /Admin/Products
    public async Task<IActionResult> Products()
    {
        if (!IsAdmin()) return Forbid();
        var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
        return View(products);
    }

    // GET /Admin/CreateProduct
    public IActionResult CreateProduct()
    {
        if (!IsAdmin()) return Forbid();
        return View(new Product());
    }

    // POST /Admin/CreateProduct
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(Product model)
    {
        if (!IsAdmin()) return Forbid();
        if (!ModelState.IsValid) return View(model);
        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Products));
    }

    // GET /Admin/EditProduct/5
    public async Task<IActionResult> EditProduct(int id)
    {
        if (!IsAdmin()) return Forbid();
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    // POST /Admin/EditProduct/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(int id, [Bind("Id,Slug,Name,Category,Price,Color,Material,Image,Description,Details")] Product model)
    {
        if (!IsAdmin()) return Forbid();
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        _db.Products.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Products));
    }

    // POST /Admin/DeleteProduct/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        if (!IsAdmin()) return Forbid();
        var product = await _db.Products.FindAsync(id);
        if (product is not null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Products));
    }

    // GET /Admin/Users
    public async Task<IActionResult> Users()
    {
        if (!IsAdmin()) return Forbid();
        var users = await _db.Users.OrderBy(u => u.Username).ToListAsync();
        return View(users);
    }

    // GET /Admin/Orders
    public async Task<IActionResult> Orders()
    {
        if (!IsAdmin()) return Forbid();
        var orders = await _db.Orders.Include(o => o.Items).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return View(orders);
    }
}
