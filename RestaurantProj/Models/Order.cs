namespace RestaurantProj.Models;

//enum OrderStatus
//{
//    Created = 1,
//    Cancelled = 2,
//    Ready = 3,
//    Delivered = 5
//}

public class Order
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    //public int UserId { get; set; }

 
   // public int Status { get; set; }
    //public User User { get; set; } = new User();
    public List<OrderDetail> OrderDetails { get; set; } = new();
}

