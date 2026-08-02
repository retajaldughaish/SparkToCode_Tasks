using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }


        //  Product Relationship: One-to-Many (One Category can have many Products)
        public List<Product> Products { get; set; } = new List<Product>();
    }
}