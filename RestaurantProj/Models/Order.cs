using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantProj.Models
{
    public enum OrderStatus
    {
        PREPARING = 1,
        READY = 2,
        SERVED = 3,
        Cancelled = 4,
    }
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }  // Added OrderStatus property
        public List<OrderDetail> OrderDetails { get; set; } = new();
        //test
        [ForeignKey("Table")]
        public int TableId { get; set; }
        public Table? Table { get; set; }
    }


    public class OrderDto
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
    }


    public class CreateOrderDto
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
    }





}


