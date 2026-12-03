using System.ComponentModel.DataAnnotations;

namespace TechShop.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Įveskite kategorijos pavadinimą")]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}