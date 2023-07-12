namespace RestaurantProj.Models;
public class ProductGroup  : BaseEntity
{
    //public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
  
    public List<Product> Products { get; } = new();
}

public class ProductGroupDto : BaseEntity
{
    //public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

