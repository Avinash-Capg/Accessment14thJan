using System.Collections.Generic;

namespace WorkForceMgmtSystem.Domain
{
    class EmployeeInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public List<string> Skills { get; set; }
    }
}