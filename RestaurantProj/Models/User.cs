using Microsoft.AspNetCore.Identity;

namespace RestaurantProj.Models
{
    public enum UserRole
    {
        Admin = 1,
        Cashier = 2,
        Waiter =3
    }

    public class User: IdentityUser
    {
        public static UserRole Role { get; set; }
    }
}
