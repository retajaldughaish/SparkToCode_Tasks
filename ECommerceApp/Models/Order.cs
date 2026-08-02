using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerceApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }


        //  Place Order Relationship: One-to-Many (One User can have many Orders)
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }


        // Have Review Relationship: One-to-One (One Order can have zero or one Review)
        public Review Review { get; set; }


        // Order Product Relationship: Many-to-Many (One Product can be in many Orders and One Order can have many Products)
        public List<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}