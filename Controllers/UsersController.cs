using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TechShop.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public UsersController(
        UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    // Vartotojų sąrašas
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();

        var roles = new Dictionary<string, string>();

        foreach (var user in users)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            roles[user.Id] = string.Join(", ", userRoles);
        }

        ViewBag.Roles = roles;

        return View(users);
    }

    // Vartotojo rolės keitimas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(
        string id, string role)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        if (role != "Customer" && role != "Manager")
        {
            return BadRequest();
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (currentRoles.Contains("Admin"))
        {
            TempData["Error"] =
                "Administratoriaus rolės keisti negalima.";

            return RedirectToAction("Index");
        }

        if (currentRoles.Contains(role))
        {
            return RedirectToAction("Index");
        }

        var addResult =
            await _userManager.AddToRoleAsync(user, role);

        if (!addResult.Succeeded)
        {
            TempData["Error"] = "Nepavyko pridėti rolės.";

            return RedirectToAction("Index");
        }

        var removeResult =
            await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

        if (!removeResult.Succeeded)
        {
            await _userManager.RemoveFromRoleAsync(user, role);

            TempData["Error"] = "Nepavyko pakeisti rolės.";

            return RedirectToAction("Index");
        }

        await _userManager.UpdateSecurityStampAsync(user);

        TempData["Success"] =
            "Vartotojo rolė sėkmingai pakeista.";

        return RedirectToAction("Index");
    }
}