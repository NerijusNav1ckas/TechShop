using System.ComponentModel.DataAnnotations;

namespace TechShop.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Įveskite el. paštą")]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Įveskite slaptažodį")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}