using System.ComponentModel.DataAnnotations;

namespace RestaurantProj.Controllers;

public class Out
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; }= string.Empty;
    [Required]
    public string Email { get; set; }= string.Empty;
};
