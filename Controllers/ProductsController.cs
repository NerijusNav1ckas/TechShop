using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;

namespace TechShop.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? search, int? categoryId)
    {
        var products = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(p => p.Name.Contains(search));
        }

        if (categoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == categoryId);
        }

        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        // Perduodame pranešimus į puslapį
        ViewBag.Error = TempData["Error"];
        ViewBag.Success = TempData["Success"];

        return View(products.ToList());
    }

    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Create(Product product)
    {
        ModelState.Remove("ImageUrl");
        product.ImageUrl = product.ImageUrl ?? "";

        if (!_context.Categories.Any(c => c.Id == product.CategoryId))
        {
            ModelState.AddModelError(
                "CategoryId", "Pasirinkite kategoriją");
        }

        if (ModelState.IsValid)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        ViewBag.Categories = _context.Categories.ToList();

        return View(product);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        ViewBag.Categories = _context.Categories.ToList();

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Edit(int id, Product product)
    {
        ModelState.Remove("ImageUrl");
        product.ImageUrl = product.ImageUrl ?? "";

        if (!_context.Categories.Any(c => c.Id == product.CategoryId))
        {
            ModelState.AddModelError(
                "CategoryId", "Pasirinkite kategoriją");
        }

        var existingProduct = _context.Products.Find(id);

        if (existingProduct == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.CategoryId = product.CategoryId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        ViewBag.Categories = _context.Categories.ToList();

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        // Tikriname, ar prekė turi užsakymų
        if (_context.Orders.Any(o => o.ProductId == id))
        {
            TempData["Error"] =
                "Negalima pašalinti prekės " +
                product.Name + ", nes ji turi užsakymų.";

            return RedirectToAction("Index");
        }

        try
        {
            _context.Products.Remove(product);
            _context.SaveChanges();

            TempData["Success"] =
                "Prekė sėkmingai pašalinta.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Nepavyko pašalinti prekės.";
        }

        return RedirectToAction("Index");
    }
}