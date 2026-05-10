using System;
using System.Collections.Generic;

namespace BizzyQCU.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int EnterpriseId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string OrderNote { get; set; }
        public string CustomerLocation { get; set; }
        public string StoreName { get; set; }

       
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}