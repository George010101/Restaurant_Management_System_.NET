using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantProj.Models;

public class OrderDetail : BaseEntity
{
  //  public int OrderDetailId { get; set; }
  
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public Status ProductStatus { get; set; }
    
    //public Order Order { get; set; } = new Order();
    //public Product? Product { get; set; }
    public int Quantity { get; set; }

    public string? ProductName { get; set; }

    public decimal Price { get; set; } = 0;


    [ForeignKey("Order")] //when Order has an OrderDetail list, OrderDetail must have a foreign ket to Order. 
    public int OrderId { get; set; }
    //public Order Order { get; set; }
}

public class OrderDetailDto 
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public Status ProductStatus { get; set; }
    public decimal Price { get; set; }

    public string? ProductName { get; set; }
}