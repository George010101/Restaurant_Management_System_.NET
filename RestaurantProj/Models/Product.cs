namespace RestaurantProj.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
    public int ProductGroupId { get; set; }
   
    
    //public ProductGroup ProductGroup { get; set; } = new ProductGroup();
}

