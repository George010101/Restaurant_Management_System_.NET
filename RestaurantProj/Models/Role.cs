namespace RestaurantProj.Models;
public class Role
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<UserInfo>? Users { get; }
}


public class RoleDto
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}