using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantProj.Models;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;

    [ForeignKey("ProductGroup")]
    public int ProductGroupId { get; set; }
    
    //public ProductGroup? ProductGroup { get; set; }

}

