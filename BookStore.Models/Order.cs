using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public DateTime OrderedAt { get; set; }
        public bool IsDelivered { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
