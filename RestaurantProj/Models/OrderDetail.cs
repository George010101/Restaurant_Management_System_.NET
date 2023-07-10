namespace RestaurantProj.Models;

public class OrderDetail
{
    public int OrderDetailId { get; set; }
  
    public int ProductId { get; set; }
    
    //public Order Order { get; set; } = new Order();
    //public Product? Product { get; set; }
    public int Quantity { get; set; }

    public decimal Price { get; set; } = 0;
}

