using System;
using System.Collections.Generic;
using System.Text;

namespace EFCorePart1.Models
{
    public class BankAccount
    {
        public int AccountId { get; set; }
        public string HolderName { get; set; }
        public double Balance { get; set; }
    }
}
