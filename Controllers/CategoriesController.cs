using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TechShop.Data;
using TechShop.Models;

namespace TechShop.Controllers;

[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Kategorijų sąrašas
    public IActionResult Index()
    {
        var categories = _context.Categories.ToList();

        return View(categories);
    }

    // Kategorijos pridėjimo forma
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Kategorijos išsaugojimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Category category)
    {
        if (ModelState.IsValid)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        return View(category);
    }

    // Kategorijos redagavimo forma
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var category = _context.Categories.Find(id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // Kategorijos pakeitimų išsaugojimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Category category)
    {
        var existingCategory = _context.Categories.Find(id);

        if (existingCategory == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existingCategory.Name = category.Name;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        return View(category);
    }

    // Kategorijos šalinimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var category = _context.Categories.Find(id);

        if (category == null)
        {
            return NotFound();
        }

        if (_context.Products.Any(p => p.CategoryId == id))
        {
            TempData["Error"] = "Negalima šalinti kategorijos, kurioje yra prekių.";

            return RedirectToAction("Index");
        }

        _context.Categories.Remove(category);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}