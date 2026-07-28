using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCorePart1.Models
{
    public class BankAccount
    {
        [Key]
        public int AccountId { get; set; }
        public string HolderName { get; set; }
        public double Balance { get; set; }
    }
}
