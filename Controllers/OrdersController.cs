using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechShop.Data;
using TechShop.Models;

namespace TechShop.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Užsakymų sąrašas
    public IActionResult Index()
    {
        var orders = _context.Orders
            .Include(o => o.Product)
            .Include(o => o.User)
            .AsQueryable();

        if (!User.IsInRole("Admin") &&
            !User.IsInRole("Manager"))
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            orders = orders.Where(o => o.UserId == userId);
        }

        return View(orders
            .OrderByDescending(o => o.OrderDate)
            .ToList());
    }

    // Užsakymo forma
    [HttpGet]
    [Authorize(Roles = "Customer")]
    public IActionResult Create(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // Užsakymo sukūrimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Customer")]
    public IActionResult Create(int id, int quantity)
    {
        using var transaction =
            _context.Database.BeginTransaction(
                System.Data.IsolationLevel.Serializable);

        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        if (quantity <= 0 || quantity > product.Quantity)
        {
            ViewBag.Error = "Netinkamas prekių kiekis.";

            return View(product);
        }

        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Unauthorized();
        }

        var order = new Order
        {
            UserId = userId,
            ProductId = product.Id,
            Quantity = quantity,
            TotalPrice = product.Price * quantity,
            OrderDate = DateTime.Now,
            Status = "Naujas"
        };

        product.Quantity -= quantity;

        _context.Orders.Add(order);
        _context.SaveChanges();

        transaction.Commit();

        return RedirectToAction("Index");
    }

    // Užsakymo būsenos keitimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult ChangeStatus(int id, string status)
    {
        using var transaction =
            _context.Database.BeginTransaction(
                System.Data.IsolationLevel.Serializable);

        var order = _context.Orders.Find(id);

        if (order == null)
        {
            return NotFound();
        }

        if (order.Status == "Atšauktas" ||
            order.Status == "Įvykdytas")
        {
            TempData["Error"] =
                "Šio užsakymo būsenos keisti negalima.";

            return RedirectToAction("Index");
        }

        if (status != "Naujas" &&
            status != "Vykdomas" &&
            status != "Įvykdytas")
        {
            return BadRequest();
        }

        order.Status = status;

        _context.SaveChanges();
        transaction.Commit();

        TempData["Success"] =
            "Užsakymo būsena pakeista.";

        return RedirectToAction("Index");
    }

    // Užsakymo atšaukimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Manager,Customer")]
    public IActionResult Cancel(int id)
    {
        using var transaction =
            _context.Database.BeginTransaction(
                System.Data.IsolationLevel.Serializable);

        var order = _context.Orders
            .Include(o => o.Product)
            .FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        bool isStaff =
            User.IsInRole("Admin") ||
            User.IsInRole("Manager");

        // Klientas gali atšaukti tik savo užsakymą
        if (!isStaff && order.UserId != userId)
        {
            return Forbid();
        }

        // Tikriname užsakymo būseną
        if (order.Status != "Naujas" &&
            !(isStaff && order.Status == "Vykdomas"))
        {
            TempData["Error"] =
                "Šio užsakymo atšaukti negalima.";

            return RedirectToAction("Index");
        }

        if (order.Product == null)
        {
            TempData["Error"] = "Prekė nerasta.";

            return RedirectToAction("Index");
        }

        try
        {
            // Grąžiname prekes į sandėlį
            order.Product.Quantity += order.Quantity;

            // Pakeičiame užsakymo būseną
            order.Status = "Atšauktas";

            _context.SaveChanges();
            transaction.Commit();

            TempData["Success"] =
                "Užsakymas atšauktas. Prekės grąžintos į sandėlį.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Nepavyko atšaukti užsakymo. Bandykite dar kartą.";
        }

        return RedirectToAction("Index");
    }
}