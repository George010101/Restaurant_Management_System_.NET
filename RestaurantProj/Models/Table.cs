namespace RestaurantProj.Models;

public class Table
{
    public int TableId { get; set; }
    public int Floor { get; set; } = 0;
    public int Seats { get; set; } = 1;
}
