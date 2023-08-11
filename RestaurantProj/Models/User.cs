using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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
        public  UserRole Role { get; set; }
    }
}
