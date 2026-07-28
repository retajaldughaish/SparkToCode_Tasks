using EFCoreProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject
{
    public class ProjectContext : DbContext
    {
        // 1 - Register Models 

        public DbSet<Employee> employees { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Dependent> dependents { get; set; }
        public DbSet<Project> projects { get; set; }
        public DbSet<DeptLocation> deptLocations { get; set; }
        public DbSet<empProj> empProjs { get; set; }


        // 2 - Connect To Database

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Server =DESKTOP-UJJ470V\SQLEXPRESS01;Database=CompanyProjectDB;Trusted_Connection=True;TrustServerCertificate=True;"
                );
        }
    }
}