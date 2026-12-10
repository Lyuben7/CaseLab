using CaseLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaseLab.Controllers;

public class CartController : Controller
{
    private readonly CartService _cart;

    public CartController(CartService cart)
    {
        _cart = cart;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(string slug, string? returnUrl)
    {
        _cart.Add(slug);
        return RedirectToLocal(returnUrl, openCart: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Change(string slug, int amount, string? returnUrl)
    {
        _cart.Change(slug, amount);
        return RedirectToLocal(returnUrl, openCart: true);
    }

    private IActionResult RedirectToLocal(string? returnUrl, bool openCart)
    {
        var url = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Action("Index", "Home") ?? "/";

        var separator = url.Contains('?') ? "&" : "?";
        return Redirect(openCart ? $"{url}{separator}cart=open" : url);
    }
}
