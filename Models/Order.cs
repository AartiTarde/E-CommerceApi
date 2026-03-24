using System;
using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models
{
    public class Order
    {
        public long OrderId { get; set; }

        public long? UserId { get; set; }
        public long? ProductId { get; set; }
        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; }

        public string PaymentStatus { get; set; }

        public string ShippingStatus { get; set; }

        public string OrderNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}