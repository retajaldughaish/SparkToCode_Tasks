using EFCoreProject.Models;

namespace EFCoreProject
{
    public class Program
    {
        static void Main(string[] args)
        {
            ProjectContext context = new ProjectContext();

            // Add Data On Table Employees

            //Employee e1 = new Employee();
            ////e1.EmpName = "Retaj";
            ////e1.EmployeeSalary = 1000;
            ////e1.EmployeeSsn = 234334;
            ////e1.EmployeeAge = 22;

            ////context.employees.Add(e1);
            ////context.SaveChanges();

            // Case 1 Register Employee

            //Console.WriteLine("Register Employee");

            //Employee e1 = new Employee();

            //Console.Write("Enter Name: ");
            //e1.EmpName = Console.ReadLine();

            //Console.Write("Enter Age: ");
            //e1.EmployeeAge = int.Parse(Console.ReadLine());

            //Console.Write("Enter Salary: ");
            //e1.EmployeeSalary = double.Parse(Console.ReadLine());

            //Console.Write("Enter Ssn: ");
            //e1.EmployeeSsn = int.Parse(Console.ReadLine());

            //context.employees.Add(e1);
            //context.SaveChanges();


            // Case 2 Delete Employee

            //Console.Write("Enter Employee ID to Delete: ");
            //int id = int.Parse(Console.ReadLine());

            //Employee employee = context.employees.FirstOrDefault(e => e.EmployeeId == id);
            //if (employee == null)
            //{
            //    Console.WriteLine("Employee not Found");
            //}
            //else
            //{
            //    context.employees.Remove(employee);
            //    context.SaveChanges();
            //}

            // Case 3 Update Employee

            Console.Write("Enter Employee ID to Update: ");
            int Id = int.Parse(Console.ReadLine());

            Employee employee = context.employees.FirstOrDefault(e => e.EmployeeID == Id);
            if (employee == null)
            {
                Console.WriteLine("Employee not Found.");
            }
            else
            {
                employee.EmployeeSalary += 200;
                context.SaveChanges();
            }


        }
    }
}
