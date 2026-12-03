using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechShop.Models;

public class Order
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";

    public IdentityUser? User { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Naujas";
}