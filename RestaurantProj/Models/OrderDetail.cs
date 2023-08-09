using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantProj.Models;

//public enum ProductStatus
//{
//    PREPARING = 1,
//    READY = 2,
//    SERVED = 3,
//    CANCELLED = 4
//}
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
}

public class OrderDetailDto 
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public Status ProductStatus { get; set; }
    public decimal Price { get; set; }
}