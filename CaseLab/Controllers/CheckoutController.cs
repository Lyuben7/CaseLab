using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CaseLab.Data;
using CaseLab.Models;
using CaseLab.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaseLab.Controllers;

public class CheckoutController : Controller
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public CheckoutController(AppDbContext db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    // GET /Checkout
    public IActionResult Index()
    {
        if (_cart.Count == 0) return RedirectToAction("Index", "Catalog");
        var vm = new CheckoutViewModel
        {
            Items = _cart.GetItems(),
            Total = _cart.Total
        };
        var name = User.Identity?.Name;
        if (!string.IsNullOrEmpty(name)) vm.CustomerName = name;
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (!string.IsNullOrEmpty(email)) vm.CustomerEmail = email;
        return View(vm);
    }

    // POST /Checkout
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel vm)
    {
        if (_cart.Count == 0) return RedirectToAction("Index", "Catalog");
        if (!ModelState.IsValid)
        {
            vm.Items = _cart.GetItems();
            vm.Total = _cart.Total;
            return View(vm);
        }
        var items = _cart.GetItems();
        var order = new Order
        {
            CustomerName = vm.CustomerName,
            CustomerEmail = vm.CustomerEmail,
            Phone = vm.Phone,
            Address = vm.Address,
            City = vm.City,
            Total = _cart.Total,
            Items = items.Select(i => new OrderItem
            {
                ProductName = i.Product.Name,
                ProductSlug = i.Product.Slug,
                UnitPrice = i.Product.Price,
                Quantity = i.Quantity
            }).ToList()
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        _cart.Clear();
        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    // GET /Checkout/Confirmation/{id}
    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }
}
