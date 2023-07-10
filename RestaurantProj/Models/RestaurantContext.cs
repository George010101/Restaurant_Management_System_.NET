using Microsoft.EntityFrameworkCore;
namespace RestaurantProj.Models;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class RestaurantContext : IdentityUserContext<IdentityUser>
{
    public DbSet<UserInfo> UsersInfo { get; set; } 
    public DbSet<Role> Roles { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductGroup> ProductGroups { get; set; }
    public DbSet<Table> Tables { get; set; }

    public string DbPath { get; }

    public RestaurantContext()
    {
        var Folder = Environment.SpecialFolder.LocalApplicationData;
        var Path = Environment.GetFolderPath(Folder);
        DbPath = System.IO.Path.Join(Path, "restaurant.db"); //forming the full path to the restaurantdb database. 
    
    
    } 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // ...
    }
    protected override void OnConfiguring(DbContextOptionsBuilder Options)
        => Options.UseSqlite($"Data Source={DbPath}");
}