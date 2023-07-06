using System;
using System.Collections.Generic;

namespace RestaurantProj.Models
{
    public enum OrderStatus
    {
        PREPARING = 1,
        READY = 2,
        SERVED = 3
    }public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int TableNumber { get; set; }
        public OrderStatus OrderStatus { get; set; }  // Added OrderStatus property
        public List<OrderDetail> OrderDetails { get; set; } = new();
    }


    public class OrderDto
    {

        public int OrderId { get; set;}
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }  // Added OrderStatus property
        public int TableNumber { get; set; }
    }



}


