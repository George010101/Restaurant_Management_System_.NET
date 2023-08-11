using Microsoft.EntityFrameworkCore;
namespace RestaurantProj.Models;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using RestaurantProj.Controllers;

public class RestaurantContext : IdentityUserContext<User>
{
    //public DbSet<User> UsersInfo { get; set; } 
    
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
        //modelBuilder.Entity<Order>().HasMany(x => x.OrderDetails).WithOne(x => x.Order).HasForeignKey(x => x.OrderId);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder Options) //File Based Sqlite Database.
        => Options.UseSqlite($"Data Source={DbPath}");
}