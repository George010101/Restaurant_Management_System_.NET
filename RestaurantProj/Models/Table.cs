namespace RestaurantProj.Models;

public class Table : BaseEntity
{
    //public int TableId { get; set; }
    public string Floor { get; set; } = "Ground";
    public string Seats { get; set; } = string.Empty;
}
