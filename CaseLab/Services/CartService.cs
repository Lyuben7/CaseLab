using System.Text.Json;
using CaseLab.Data;
using CaseLab.Models;

namespace CaseLab.Services;

public class CartService
{
    private const string SessionKey = "caselab-cart";
    private const int MaxQuantityPerItem = 99;
    private List<CartItem>? _cached;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AppDbContext _db;

    public CartService(IHttpContextAccessor httpContextAccessor, AppDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    private List<CartItem> LoadItems()
    {
        var quantities = ReadQuantities();
        if (quantities.Count == 0)
        {
            return [];
        }

        var slugs = quantities.Keys.ToList();
        var products = _db.Products
            .Where(product => slugs.Contains(product.Slug))
            .ToList();

        return products
            .Select(product => new CartItem
            {
                Product = product,
                Quantity = quantities[product.Slug]
            })
            .Where(item => item.Quantity > 0)
            .ToList();
    }

    public List<CartItem> GetItems() => _cached ??= LoadItems();

    public int Count => GetItems().Sum(item => item.Quantity);

    public decimal Total => GetItems().Sum(item => item.LineTotal);

    public void Add(string slug)
    {
        if (!_db.Products.Any(product => product.Slug == slug))
        {
            return;
        }

        var quantities = ReadQuantities();
        quantities[slug] = Math.Min(quantities.GetValueOrDefault(slug) + 1, MaxQuantityPerItem);
        Save(quantities);
        _cached = null;
    }

    public void Change(string slug, int amount)
    {
        if (!_db.Products.Any(product => product.Slug == slug))
        {
            return;
        }

        var quantities = ReadQuantities();
        var next = Math.Clamp(quantities.GetValueOrDefault(slug) + amount, 0, MaxQuantityPerItem);
        if (next <= 0)
        {
            quantities.Remove(slug);
        }
        else
        {
            quantities[slug] = next;
        }

        Save(quantities);
        _cached = null;
    }

    public void Clear()
    {
        Session?.Remove(SessionKey);
        _cached = null;
    }

    private Dictionary<string, int> ReadQuantities()
    {
        var json = Session?.GetString(SessionKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>();
        }
    }

    private void Save(Dictionary<string, int> quantities)
    {
        Session?.SetString(SessionKey, JsonSerializer.Serialize(quantities));
    }

    private ISession? Session => _httpContextAccessor.HttpContext?.Session;
}
