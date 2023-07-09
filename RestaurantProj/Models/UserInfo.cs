using System.Data;

namespace RestaurantProj.Models;

public class UserInfo
{
    public int UserInfoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public int RoleId { get; set; }
   
    //public Role Role { get; set; } = new Role();
}
