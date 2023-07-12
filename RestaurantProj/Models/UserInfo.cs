using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace RestaurantProj.Models;

//Entity Framework Automatically identifies a Table's PK by the convention of ID or TableNameID.
public class UserInfo : BaseEntity
{
    //public int UserInfoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    [ForeignKey("Role")]
    public int RoleId { get; set; }
   
    //public Role Role { get; set; } = new Role();
}
