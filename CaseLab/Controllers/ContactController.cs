using CaseLab.Data;
using CaseLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace CaseLab.Controllers;

public class ContactController : Controller
{
    private readonly AppDbContext _db;

    public ContactController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index() => View(new ContactMessage());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.CreatedAt = DateTime.UtcNow;
        _db.ContactMessages.Add(model);
        await _db.SaveChangesAsync();

        TempData["ContactSuccess"] = "Благодарим! Запитването е записано в базата данни. Това е учебен проект – няма реално изпращане на имейл.";
        return RedirectToAction(nameof(Index));
    }
}
