using System.Collections.Generic;
using WorkForceMgmtSystem.Domain;

namespace WorkForceMgmtSystem.Storage
{
    class AppData
    {
        public static List<EmployeeInfo> GetEmployees()
        {
            return new List<EmployeeInfo>
            {
                new EmployeeInfo { Id = 1, Name = "Avinash", Department = "HR", Salary = 95000, Skills = new List<string>{ "Communication" } },
                new EmployeeInfo { Id = 2, Name = "Mahesh", Department = "IT", Salary = 80000, Skills = new List<string>{ "C#", "SQL" } },
                new EmployeeInfo { Id = 3, Name = "Ankit", Department = "IT", Salary = 75000, Skills = new List<string>{ "LINQ", "C#" } },
                new EmployeeInfo { Id = 4, Name = "Mahesh", Department = "CSE", Salary = 55000, Skills = new List<string>{ "Excel" } },
                new EmployeeInfo { Id = 2, Name = "Yash", Department = "IT", Salary = 5000, Skills = new List<string>{ "C#", "SQL" } }
            };
        }

        public static List<ProjectInfo> GetProjects()
        {
            return new List<ProjectInfo>
            {
                new ProjectInfo { ProjectId = 101, EmployeeId = 1, ProjectName = "HRSystem" },
                new ProjectInfo { ProjectId = 102, EmployeeId = 2, ProjectName = "BillingApp" },
                new ProjectInfo { ProjectId = 103, EmployeeId = 3, ProjectName = "EmployeePortal" }
            };
        }
    }
}