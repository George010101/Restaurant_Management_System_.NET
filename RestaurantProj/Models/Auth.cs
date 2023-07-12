using Auth0.ManagementApi.Models;
using RestaurantProj.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

    //[Required]
    //public string Role { get; set; }= string.Empty;
    [ForeignKey("User")]
    public UserRole Role { get; set; }
};

public class UserLoginDto
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
  
};
