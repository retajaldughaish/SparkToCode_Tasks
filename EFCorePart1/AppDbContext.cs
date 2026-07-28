using EFCorePart1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCorePart1
{
    public class AppDbContext : DbContext
    {
        public DbSet<BankAccount> BankAccounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Server =DESKTOP-UJJ470V\SQLEXPRESS01;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
