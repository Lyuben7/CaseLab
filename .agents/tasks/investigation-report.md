# CaseLab — Investigation Report

**Scope:** ASP.NET MVC project at `CaseLab/` plus static HTML prototype at the workspace root.  
**Date:** 2025-07

---

## Executive Summary

The project is a well-structured learning project. There are **no critical security holes** — no SQL injection, no XSS vectors, no hardcoded production secrets. The main improvable areas are:

1. **Medium-security issue:** The session cookie has no security hardening flags set (no `HttpOnly`/`Secure`/`SameSite` override), and there is no cart-quantity upper bound, allowing a session to accumulate arbitrary quantities.
2. **Performance issue:** `CartService` hits the database 2–4× per rendered request because `Count`, `Total`, and `GetItems()` are computed independently in the layout and the cart panel (3 separate `GetItems()` calls per page load).
3. **Architectural issue:** Categories are hardcoded in three places (the Razor view, the HTML prototype, and the seeder); they will drift if a new product category is added.
4. **UX issue:** The `Profile.cshtml` view is unreachable via normal navigation — `AccountController.Login (GET)` returns `View("Profile")` without passing a model, and no `[Authorize]` guard redirects there after login.
5. **Quick wins:** Missing `[MaxLength]` on `Product` string fields, `ContactMessage.Subject` has no length cap, `PriceHelper.Euro` uses a locale-unsafe string replacement, the `Product.Image` path starts with `/assets/` (absolute) which breaks if the app is hosted under a sub-path, and `UseSession` is registered after `UseRouting` but that ordering is acceptable — however the session timeout is never configured.

---

## 1. Security

### 1.1 Session cookie — no explicit security flags
**File:** `CaseLab/Program.cs` — `builder.Services.AddSession()`  
No `options` callback is provided, so the session cookie gets ASP.NET's defaults. In production those defaults include `HttpOnly=true` but do **not** enforce `Secure=true` or `SameSite=Strict/Lax`. On an HTTP deployment (common for learning projects), the session cookie travels in plain text.

**Recommendation:** Add an explicit session options callback:
```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // or Always for production
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.IsEssential = true;
});
```

### 1.2 No cart quantity upper bound
**File:** `CaseLab/Services/CartService.cs` — `Add()` and `Change()` methods  
A user can POST to `/Cart/Add` in a loop and store arbitrary quantities (e.g. `int.MaxValue`) in their session JSON. `LineTotal` is `Price * Quantity` as a `decimal`, which will overflow at extreme values. The `Change` method accepts `amount` from a hidden field (`<input name="amount" value="-1" />`), so a crafted POST with `amount = 999999` is accepted without validation.

**Recommendation:** Clamp quantities in `CartService.Add()` and `CartService.Change()`:
```csharp
private const int MaxQuantityPerItem = 99;
// In Add():
quantities[slug] = Math.Min(quantities.GetValueOrDefault(slug) + 1, MaxQuantityPerItem);
// In Change():
quantities[slug] = Math.Clamp(quantities.GetValueOrDefault(slug) + amount, 0, MaxQuantityPerItem);
```
Also add `[Range(−99, 99)]` on `CartController.Change`'s `amount` parameter, or at minimum validate it server-side.

### 1.3 Login hint exposes demo credentials in production HTML
**File:** `CaseLab/Views/Account/Login.cshtml` — `<div class="demo-info">` block  
The view renders the demo email and password directly in the page HTML. This is intentional for a school demo but should be wrapped in an environment check if the project is ever deployed beyond localhost:
```razor
@if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development") { ... }
```

### 1.4 No secrets hardcoded — no issue
`appsettings.json` only contains the SQLite connection string (`Data Source=caselab.db`) with no password. The JWT/cookie signing key is derived from ASP.NET's data protection system. ✓

---

## 2. Architecture

### 2.1 Categories hardcoded in three places
**Files:**
- `CaseLab/Views/Catalog/Index.cshtml` — `new[] { "Всички", "Пастелни", "Шарени", "Изчистени", "Тъмни" }`
- Root `catalog.html` — `<option>` elements in the category select
- `CaseLab/Data/DbSeeder.cs` — product `Category` values

If a new category is seeded, the filter dropdown silently omits it. The correct fix is to query the distinct categories from the database in `CatalogController.Index()` and pass them via `ViewBag.Categories`, removing the hardcoded list from the view.

### 2.2 Cart computed three times per page render
**File:** `CaseLab/Views/Shared/_Layout.cshtml`  
The layout calls `Cart.Count`, `Cart.GetItems()` (to check `.Count == 0`), `Cart.GetItems()` again inside `@foreach`, and `Cart.Total` — four property accesses that all call `GetItems()` internally, which each executes a database query. On a page with a non-empty cart that is **three database round-trips** just for the sidebar cart panel, plus the page's own query.

**File:** `CaseLab/Services/CartService.cs` — `Count` and `Total` properties each call `GetItems()`.

**Recommendation:** Add a request-scoped cache inside `CartService`. Because `CartService` is already registered as `Scoped`, a simple backing field suffices:
```csharp
private List<CartItem>? _cached;
public List<CartItem> GetItems() => _cached ??= LoadItems();
```
Invalidate `_cached = null` at the end of `Add()` and `Change()`.

### 2.3 `AccountController.Login (GET)` returns `Profile` view without model
**File:** `CaseLab/Controllers/AccountController.cs` — `Login()` GET action (line ~22):
```csharp
if (User.Identity?.IsAuthenticated == true)
{
    return View("Profile");
}
```
`Profile.cshtml` reads `User.FindFirst(ClaimTypes.Email)` from the claims principal, so it does not need a model. This works, but is non-obvious. The cleaner pattern is a dedicated `[Authorize] public IActionResult Profile() => View();` action with its own route, so that `/Account/Profile` is a navigable URL and the redirect after login goes there.

### 2.4 No service layer — acceptable for project scope
The controllers call `AppDbContext` directly. For this scale (5 controllers, one database entity type per controller) a service layer is not warranted. The existing `CartService` demonstrates the pattern correctly.

---

## 3. Data Layer

### 3.1 Missing database index on `Product.Category`
**File:** `CaseLab/Data/AppDbContext.cs` — `OnModelCreating`  
`AppDbContext` declares indexes on `Product.Slug` (unique) and `User.Email` (unique), but not on `Product.Category`. The catalog filter query (`WHERE Category = @category`) performs a full table scan. With only 12 rows this is irrelevant now, but declaring the index is a one-line best practice:
```csharp
modelBuilder.Entity<Product>().HasIndex(p => p.Category);
```

### 3.2 Missing index on `ContactMessage.CreatedAt`
**File:** `CaseLab/Data/AppDbContext.cs`  
If an admin view is later added to list messages ordered by date, an index would be needed. No issue today, but worth noting.

### 3.3 No raw SQL — no injection risk
All queries use EF Core LINQ operators (`Where`, `FirstOrDefault`, `Contains`). EF parameterizes all values. ✓

### 3.4 `ContactMessage.Subject` has no max-length constraint
**File:** `CaseLab/Models/ContactMessage.cs`  
`Name` has `[StringLength(80)]`, `Email` has `[StringLength(120)]`, `Message` has `[StringLength(1500)]`, but `Subject` has only `[Required]` with no length limit. While the view enforces it via `<select>`, a direct POST can send an arbitrary string. Add `[StringLength(100)]`.

---

## 4. UX / Frontend

### 4.1 Static HTML prototype diverges from the ASP.NET app
The workspace root contains a parallel static-HTML implementation (`index.html`, `catalog.html`, `account.html`, etc.) that uses `products.js` for client-side data. The static files reference `style.css` (root-level) while the app uses `wwwroot/css/style.css`. These will silently diverge over time. If the static files are kept as a design reference, they should be clearly separated (e.g. moved to a `prototype/` subfolder) and their `README` should note they are not the running app.

### 4.2 `product.html` has no fallback content
**File:** `product.html`  
`<div id="product-details" class="product-layout"></div>` is entirely empty; content is injected by `script.js`. Without JavaScript the page shows a blank product section. The ASP.NET version (`Views/Catalog/Details.cshtml`) renders server-side and has no such issue. The HTML prototype should include a `<noscript>` message or at minimum a loading placeholder.

### 4.3 Footer says "Учебен проект · CaseLab" twice
**Files:** All HTML prototype pages — `<div class="container footer-bottom">`:
```html
<span>© CaseLab · Учебен проект</span>
<span>Учебен проект · CaseLab</span>
```
Both spans say the same thing with reversed word order. The second span likely should be a tech-stack note (matching the ASP.NET layout: "ASP.NET + SQLite").

### 4.4 `<meta name="description">` is identical on all HTML pages
Every HTML prototype page uses `"CaseLab - дипломен уеб проект за магазин за кейсове."` regardless of which page it is. Each page should have a distinct description (affects SEO and screen-reader context). The ASP.NET views have the same single description in `_Layout.cshtml`.

### 4.5 Google Maps iframe missing `sandbox` attribute
**Files:** `contact.html` and `Views/Contact/Index.cshtml`  
The Google Maps `<iframe>` has no `sandbox` attribute. Adding `sandbox="allow-scripts allow-same-origin"` limits what the embedded frame can do. This is a low-risk hardening measure.

### 4.6 `autocomplete="off"` on login inputs
**File:** `Views/Account/Login.cshtml` — `<input asp-for="Email" ... autocomplete="off">`  
Disabling autocomplete on credential fields breaks password manager autofill, which is contrary to current WCAG and security best-practice guidance (password managers improve security). Change to `autocomplete="email"` and `autocomplete="current-password"`.

---

## 5. Quick Wins

### 5.1 `PriceHelper.Euro` — locale-unsafe decimal formatting
**File:** `CaseLab/Helpers/PriceHelper.cs`
```csharp
return price.ToString("0.00").Replace('.', ',') + " €";
```
`ToString("0.00")` uses the current culture's decimal separator. If the server culture uses a comma already (e.g. `bg-BG`), `Replace('.', ',')` does nothing, and the output is correct. But if the server is set to `en-US`, the dot is replaced with a comma, giving `"12,99 €"`. The correct implementation pins the culture:
```csharp
return price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            .Replace('.', ',') + " €";
```

### 5.2 `Product` model has no validation attributes or max-length constraints
**File:** `CaseLab/Models/Product.cs`  
All string properties (`Slug`, `Name`, `Category`, `Color`, `Material`, `Image`, `Description`, `Details`) have no `[MaxLength]` or `[StringLength]` attributes. EF Core maps them to `TEXT` columns in SQLite (no server-side length enforcement), but adding attributes documents intent and enables client/model-level validation if an admin form is added. Recommended limits: `Slug` 80, `Name` 100, `Category` 50, `Color` 60, `Material` 60, `Image` 200, `Description` 300, `Details` 2000.

### 5.3 `Product.Image` stores an absolute path
**File:** `CaseLab/Data/DbSeeder.cs` — all products seeded with `Image = "/assets/..."`.  
In Razor views this renders as `<img src="/assets/blush-bloom.svg">`. That path is correct when the app is hosted at the root, but breaks under a sub-path (e.g. `/caselab/assets/...`). Store relative paths without the leading slash (`assets/blush-bloom.svg`) and use `~/assets/...` via tag helpers in the views.

### 5.4 `CatalogController.Index` calls `.ToLower()` in the LINQ Where clause
**File:** `CaseLab/Controllers/CatalogController.cs` — line ~21:
```csharp
query = query.Where(product => product.Name.ToLower().Contains(search.ToLower()));
```
EF Core translates `ToLower().Contains()` to SQL `LIKE` with `LOWER()`. SQLite `LIKE` is case-insensitive for ASCII by default, so this works. However the extra `LOWER()` call in SQL is redundant. Use `EF.Functions.Like` or just `.Contains()` directly — EF Core 10 SQLite performs a case-insensitive LIKE for `.Contains()`. This is a minor cleanup.

### 5.5 `DbSeeder.Seed` is called synchronously in `Program.cs`
**File:** `CaseLab/Program.cs`  
`DbSeeder.Seed(db)` calls `db.SaveChanges()`. The startup code path that calls it is already on an async context (`app.Services.CreateScope()` in the `using` block). The seeder could be made `async` to avoid blocking the thread pool thread during startup, though for a 12-row seed this has negligible impact.

### 5.6 `ContactController` does not validate that `Subject` is one of the allowed values
**File:** `CaseLab/Controllers/ContactController.cs` — `Index` POST  
The model's `Subject` field is `[Required]` but no `[RegularExpression]` or `[AllowedValues]` check restricts it to the three select options. A direct POST with `Subject=<script>alert(1)</script>` saves that string to the database. Razor's `@Model.Subject` will HTML-encode it on output (no stored XSS risk), but the data quality is poor. Add `[AllowedValues("Продукт и дизайн", "Съвместимост", "Друго")]` or an enum.

---

## 6. Medium-Effort Improvements

### 6.1 Add a `[Authorize]`-protected Profile page
Create a dedicated `GET /Account/Profile` action with `[Authorize]` so that:
- Unauthenticated users are automatically redirected to login (no code needed beyond the attribute).
- After `Login POST` succeeds, redirect to `Profile` instead of back to `Login`.
- `Login GET` just shows the login form (no authenticated check needed).

This removes the awkward `return View("Profile")` from the login GET action and makes the navigation model explicit.

### 6.2 Query categories dynamically
In `CatalogController.Index()`, add:
```csharp
ViewBag.Categories = await _db.Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
```
Remove the hardcoded array from `Catalog/Index.cshtml`. This keeps the filter in sync with the data automatically.

### 6.3 Add `[Route]` attributes or area conventions to make routing explicit
Currently the routing relies entirely on convention-based routing. Adding `[Route]` and `[HttpGet]`/`[HttpPost]` attributes to controllers would make the routing self-documenting and prevent accidental access via the wrong HTTP method.

### 6.4 Per-page `<meta description>` in Razor views
Inject `ViewData["Description"]` in each view and render it in `_Layout.cshtml`:
```razor
<meta name="description" content="@(ViewData["Description"] ?? "CaseLab – магазин за кейсове.")">
```
Then each view sets `ViewData["Description"] = "..."`.

### 6.5 Consolidate or remove the HTML prototype
The parallel static-HTML site in the workspace root duplicates the CSS, layout structure, and content. If it is kept as a design reference, move it to `prototype/` with its own README. If the ASP.NET app is the deliverable, the HTML files at root add confusion with no benefit.

---

## Prioritized Recommendation List

| Priority | Issue | File | Effort |
|----------|-------|------|--------|
| 1 | Cart `GetItems()` called 3–4× per request (perf) | `CartService.cs`, `_Layout.cshtml` | 15 min |
| 2 | Session cookie not hardened (security) | `Program.cs` | 5 min |
| 3 | Cart quantity not clamped (security/data quality) | `CartService.cs` | 10 min |
| 4 | `PriceHelper.Euro` locale-unsafe | `PriceHelper.cs` | 2 min |
| 5 | `ContactMessage.Subject` no max-length | `ContactMessage.cs` | 2 min |
| 6 | `Product` model missing `[MaxLength]` attributes | `Product.cs` | 10 min |
| 7 | Categories hardcoded in view | `CatalogController.cs`, `Catalog/Index.cshtml` | 20 min |
| 8 | `Profile` view unreachable via clean URL / no `[Authorize]` | `AccountController.cs` | 20 min |
| 9 | `autocomplete="off"` on login inputs | `Login.cshtml` | 2 min |
| 10 | HTML prototype diverges / footer text duplicate | Root HTML files | 10 min |
| 11 | `Product.Image` absolute path | `DbSeeder.cs`, views | 15 min |
| 12 | Missing `Product.Category` index | `AppDbContext.cs` | 2 min |
| 13 | Per-page meta description | `_Layout.cshtml`, all views | 20 min |
