using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employeeService.Core.DTO
{
    public class EmployeeResponse
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int EmployeeAge { get; set; }
        public decimal EmployeeSalary { get; set; }
    }
}
