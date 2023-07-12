namespace RestaurantProj.Models;
public class Role : BaseEntity
{
    //public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<UserInfo>? Users { get; }
}


public class RoleDto: BaseEntity
{
    //public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}