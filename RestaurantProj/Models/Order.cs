using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantProj.Models
{
    public enum Status
    {
        PREPARING = 1,
        READY = 2,
        SERVED = 3,
        CANCELLED = 4
    }
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }
        public Status Status { get; set; }  // Added Status property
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
        public Status Status { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
    }


    public class CreateOrderDto
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public Status Status { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();

       
    }





}


