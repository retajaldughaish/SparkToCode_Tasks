using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCoreProject.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        public int EmployeeSsn { get; set; }
        public string EmpName { get; set; }
        public int EmployeeAge { get; set; }
        public double EmployeeSalary { get; set; }


        // Works For 1 - M
        [ForeignKey("D")]
        public int DepartmentId { get; set; }
        public Department D { get; set; }


        // Manage
        [InverseProperty("Employee")]
        public Department ManagedDepart { get; set; }


        // Dependent 1 - 1
        public Dependent Dependent { get; set; }


        // Works On M - M
        //public List<Project> Projects { get; set; }
        public List<empProj> empProjs { get; set; }


        // Supervision
        [InverseProperty("supervisor")]
        public List<Employee> supervisee { get; set; }

        [ForeignKey("supervisor")]
        public int? SupervisorID { get; set; }
        public Employee supervisor { get; set; }
    }
}