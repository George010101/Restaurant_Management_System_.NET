namespace RestaurantProj.Models;

public enum Reserved
{
    Available = 1,
    RESERVED = 2

}
public class Table : BaseEntity
{
    //public int TableId { get; set; }
    public string Floor { get; set; } = "Ground";
    public string Seats { get; set; } = string.Empty;

    public Reserved ReserveStatus { get; set; }
}
