using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerceApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }


        //  Product Relationship: One-to-Many (One Category can have many Products)
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }


        // Order Product Relationship: Many-to-Many (One Product can be in many Orders and One Order can have many Products)
        public List<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}