using System;
using System.Collections.Generic;

namespace RestaurantProj.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderDetail> OrderDetails { get; set; } = new();
    }

    public class OrderDto
    {

        public int OrderId { get; set;}
        public DateTime OrderDate { get; set; }
    }



}


