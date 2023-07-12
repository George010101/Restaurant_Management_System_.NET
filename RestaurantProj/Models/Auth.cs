using System.ComponentModel.DataAnnotations;

namespace RestaurantProj.Controllers;

//add those two different Dto to your two different post functions. 
//and also, fix your Second post functions as it was giving an Error even when login information is correct. 
public class UserRegisterDto
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; }= string.Empty;
    [Required]
    public string Email { get; set; }= string.Empty;
};

public class UserLoginDto
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
  
};
