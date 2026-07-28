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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.D)
                .WithMany(d => d.employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.supervisor)
                .WithMany(e => e.supervisee)
                .HasForeignKey(e => e.SupervisorID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Employee)
                .WithOne(e => e.ManagedDepart)
                .HasForeignKey<Department>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Dependent>()
                .HasOne(d => d.emp)
                .WithOne(e => e.Dependent)
                .HasForeignKey<Dependent>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<empProj>()
                .HasOne(ep => ep.emp)
                .WithMany(e => e.empProjs)
                .HasForeignKey(ep => ep.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<empProj>()
                .HasOne(ep => ep.proj)
                .WithMany(p => p.empProjs)
                .HasForeignKey(ep => ep.ProjectID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DeptLocation>()
                .HasOne(dl => dl.Dept)
                .WithMany()
                .HasForeignKey(dl => dl.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        // 2 - Connect To Database

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Server =DESKTOP-UJJ470V\SQLEXPRESS01;Database=CompanyProjectDB;Trusted_Connection=True;TrustServerCertificate=True;"
                );
        }
    }
}