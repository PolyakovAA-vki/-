using System;
using System.Collections.Generic;

namespace Authoris.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int RestaurantId { get; set; }
        public int CourierId { get; set; }
        public int PaymentTypeId { get; set; }
        public int OrderStatusId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Address { get; set; }

        public Client Client { get; set; }
        public Restaurant Restaurant { get; set; }
        public Courier Courier { get; set; }
        public PaymentType PaymentType { get; set; }
        public OrderStatus OrderStatus { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}