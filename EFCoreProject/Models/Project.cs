using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCoreProject.Models
{
    public class Project
    {
        [Key]
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string ProjectLocation { get; set; }

        // Works On M - M
        //public List<Employee> Employees { get; set; }
        public List<empProj> empProjs { get; set; }
    }
}
