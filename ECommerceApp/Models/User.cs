using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceApp.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }


        //  Place Order Relationship: One-to-Many (One User can have many Orders)
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}