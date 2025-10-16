using LINQ_Queries_with_Employees_Department_Collection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Queries_with_Employees_Department_Collection
{
    internal class Program
    {
        public static List<Employee> employees = new List<Employee>()
        {
        new Employee { Id = 1, Name = "John", Department = "IT", Salary =
        60000, DepartmentId = 1 },
        new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary =
        50000, DepartmentId = 2 },
        new Employee { Id = 3, Name = "Steve", Department = "IT", Salary =
        70000, DepartmentId = 1 },
        new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary =
        80000, DepartmentId = 3 },
        new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary =
        65000, DepartmentId = 3 },
        new Employee { Id = 6, Name = "John", Department = "IT", Salary =
        60000, DepartmentId = 1 }
        };

        public static List<Department> departments = new List<Department>()
        {
        new Department { DepartmentId = 1, DepartmentName = "IT" },
        new Department { DepartmentId = 2, DepartmentName = "HR" },
        new Department { DepartmentId = 3, DepartmentName = "Finance" }
        };


        static void Main(string[] args)
        {
            Console.WriteLine("Employees with Salary>60000:");
            var filtered = employees.Where(s => s.Salary > 60000);
            foreach (var emp in filtered)
            {
                Console.WriteLine($"{emp.Name}-{emp.Salary}");
            }
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Employees Names and Salaries:");
            var projection = employees.Select(e => new { e.Name, e.Salary });
            foreach (var emp in projection)
            {
                Console.WriteLine($"{emp.Name}-{emp.Salary}");
            }
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Employees Sorted by Names (Ascending):");
            var sorted1 = employees.OrderBy(e => e.Name);
            foreach (var emp in sorted1)
            {
                Console.WriteLine($"{emp.Name}-{emp.Salary}");
            }
            Console.WriteLine("Employees Sorted by Salaries (Descending):");
            var sorted2 = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in sorted2)
            {
                Console.WriteLine($"{emp.Name}-{emp.Salary}");
            }
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Grouped by Department:");
            var groupByDepartment = employees.GroupBy(d => d.Department).Select(g => new { Department = g.Key, employees = g.Select(e => e.Name) });
            foreach (var dept in groupByDepartment)
            {
                Console.WriteLine($"{dept.Department} Department:");
                foreach (var emp in dept.employees)
                {
                    Console.WriteLine($"-{emp}");
                }
            }
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Joined Data (Employee+Department):");
            Console.WriteLine("Inner Join:");
            var innerJoin = employees.Join(
            departments,
            emp => emp.DepartmentId,
            dept => dept.DepartmentId,
            (emp, dept) => new
            {
                EmployeeName = emp.Name,
                DepartmentName = dept.DepartmentName
            }

            );
            foreach (var item in innerJoin)
            {
                Console.WriteLine($"{item.EmployeeName} - {item.DepartmentName}");
            }
            Console.WriteLine();
            Console.WriteLine("Group Join:");
            var resultGroupJoin = departments
                                  .GroupJoin(employees,
                                           dept => dept.DepartmentId,
                                           emp => emp.DepartmentId,
                                           (dept, empGroup) => new
                                           {
                                               Department = dept.DepartmentName,
                                               Employees = empGroup
                                           });
            foreach (var dept in resultGroupJoin)
            {
                Console.WriteLine($"{dept.Department}:");
                foreach (var emp in dept.Employees)
                {
                    Console.WriteLine($" - {emp.Name}");
                }
            }
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Distinct Employee Names:");
            var distinct = employees.Select(n => n.Name).Distinct();
            bool first = true;
            foreach (var name in distinct)
            {
                if (!first)
                    Console.Write(", ");

                Console.Write(name);
                first = false;
            }
            Console.WriteLine();
            Console.WriteLine("---------------------------------------");
            var pagination = employees.Skip(2).Take(2);
            Console.WriteLine("Pagination:");
            foreach (var emp in pagination)
            {
                Console.WriteLine($"Employee {emp.Id} - {emp.Name}");
            }
        }
    }
}