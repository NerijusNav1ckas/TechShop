using System.ComponentModel.DataAnnotations;

namespace TechShop.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Įveskite el. paštą")]
    [EmailAddress(ErrorMessage = "Neteisingas el. paštas")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Įveskite slaptažodį")]
    [DataType(DataType.Password)]
    [MinLength(6)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Pakartokite slaptažodį")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Slaptažodžiai nesutampa")]
    public string ConfirmPassword { get; set; } = "";
}