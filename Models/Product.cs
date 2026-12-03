using System.ComponentModel.DataAnnotations;

namespace TechShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Įveskite prekės pavadinimą")]
    public string Name { get; set; } = "";

    public string Description { get; set; } = "";

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int Quantity { get; set; }

    public string ImageUrl { get; set; } = "";

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}