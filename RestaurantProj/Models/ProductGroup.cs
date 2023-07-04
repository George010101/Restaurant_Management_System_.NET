namespace RestaurantProj.Models;
public class ProductGroup
{
    public int ProductGroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Product> Products { get; } = new();
}

