namespace RestaurantProj.Models;

public enum Reserved
{
    Available = 1,
    RESERVED = 2

}
public class Table : BaseEntity
{
    //public int TableId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Floor { get; set; } = "Ground";
    public string Seats { get; set; } = string.Empty;

    public Reserved ReserveStatus { get; set; }
}
