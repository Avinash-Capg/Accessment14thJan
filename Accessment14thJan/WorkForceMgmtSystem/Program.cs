using System;
using System.Collections.Generic;
using System.Linq;
using WorkForceMgmtSystem.Domain;
using WorkForceMgmtSystem.Storage;

namespace WorkForceMgmtSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<EmployeeInfo> employees = AppData.GetEmployees();
            List<ProjectInfo> projects = AppData.GetProjects();

            var salaryReviewCandidates = employees
                .Where(e => e.Salary > 60000)
                .ToList();

            Console.WriteLine("Salary Review Candidates");






            foreach (var e in salaryReviewCandidates)
            {
                Console.WriteLine(e.Name);
            }

            var employeeNames = employees
                .Select(e => e.Name)
                .ToList();

            Console.WriteLine("\nEmployee Names");
            foreach (var name in employeeNames)
            {
                Console.WriteLine(name);
            }

            bool hasHRDepartment = employees
                .Any(e => e.Department == "HR");

            Console.WriteLine("\nHR Department Exists");
            Console.WriteLine(hasHRDepartment);






            var departmentHeadCount = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();

            Console.WriteLine("\nDepartment Wise Count");






            foreach (var d in departmentHeadCount)
            {
                Console.WriteLine(d.Department + " : " + d.Count);
            }

            var highestPaidEmployee = employees
                .OrderByDescending(e => e.Salary)
                .FirstOrDefault();

            Console.WriteLine("\nHighest Paid Employee");
            Console.WriteLine(highestPaidEmployee.Name);






            var sortedEmployees = employees
                .OrderByDescending(e => e.Salary)
                .ThenBy(e => e.Name)
                .ToList();

            Console.WriteLine("\nSorted Employees");






            foreach (var e in sortedEmployees)
            {
                Console.WriteLine(e.Name + " - " + e.Salary);
            }

            var projectAllocationReport = employees
                .Join(
                    projects,
                    e => e.Id,
                    p => p.EmployeeId,
                    (e, p) => new
                    {
                        EmployeeName = e.Name,
                        ProjectName = p.ProjectName
                    })
                .ToList();

            Console.WriteLine("\nProject Allocation");






            foreach (var r in projectAllocationReport)
            {
                Console.WriteLine(r.EmployeeName + " -> " + r.ProjectName);
            }

            var unassignedEmployees = employees
                .Where(e => !projects.Any(p => p.EmployeeId == e.Id))
                .ToList();

            Console.WriteLine("\nUnassigned Employees");






            foreach (var e in unassignedEmployees)
            {
                Console.WriteLine(e.Name);
            }

            var skillInventory = employees
                .SelectMany(e => e.Skills)
                .Distinct()
                .ToList();

            Console.WriteLine("\nAll Skills");





            foreach (var s in skillInventory)
            {
                Console.WriteLine(s);
            }

            var topEarnersByDepartment = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    TopEmployees = g
                        .OrderByDescending(e => e.Salary)
                        .Take(3)
                        .ToList()
                })
                .ToList();

            Console.WriteLine("\nTop Earners By Department");





            
            foreach (var d in topEarnersByDepartment)
            {
                Console.WriteLine(d.Department);
                foreach (var e in d.TopEmployees)
                {
                    Console.WriteLine(e.Name + " - " + e.Salary);
                }
            }

            var uniqueEmployees = employees
                .GroupBy(e => e.Id)
                .Select(g => g.First())
                .ToList();

            Console.WriteLine("\nUnique Employees");
            foreach (var e in uniqueEmployees)
            {
                Console.WriteLine(e.Name);
            }

            int pageNumber = 1;
            int pageSize = 5;

            var pagedEmployees = employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            Console.WriteLine("\nPaged Employees");
            foreach (var e in pagedEmployees)
            {
                Console.WriteLine(e.Name);
            }
        }
    }
}