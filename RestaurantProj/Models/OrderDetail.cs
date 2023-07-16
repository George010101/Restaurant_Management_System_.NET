namespace RestaurantProj.Models;

public enum ProductStatus
{
    PREPARING = 1,
    READY = 2,
    SERVED = 3,
    Cancelled = 4
}
public class OrderDetail : BaseEntity
{
  //  public int OrderDetailId { get; set; }
  
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public ProductStatus ProductStatus { get; set; }
    
    //public Order Order { get; set; } = new Order();
    //public Product? Product { get; set; }
    public int Quantity { get; set; }

    public decimal Price { get; set; } = 0;
}

public class OrderDetailDto 
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public ProductStatus ProductStatus { get; set; }
    public decimal Price { get; set; }
}