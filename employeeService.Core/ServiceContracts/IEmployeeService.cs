using employeeService.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employeeService.Core.ServiceContracts
{
    public interface IEmployeeService
    {
        public Task<List<EmployeeResponse>> GetAllEmployeeAsync();
        public Task<EmployeeResponse> GetEmployeeByIdAsync(int id);
        public Task<EmployeeResponse> CreateEmployeeAsync(EmployeeRequest employeeRequest);
        public Task<bool> UpdateEmployeeAsync(int id,EmployeeRequest employeeRequest);
        public Task<bool> DeleteEmployeeAsync(int id);
    }
}
