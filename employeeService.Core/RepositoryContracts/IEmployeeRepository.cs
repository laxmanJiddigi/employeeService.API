using employeeService.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employeeService.Core.RepositoryContracts
{
    public interface IEmployeeRepository
    {
        public Task<Employee> GetByIdAsync(int id);
        public Task<List<Employee>> GetAllEmployeeAsync();
        public Task<Employee> CreateEmployeeAsync(Employee employee);
        public Task<Employee> UpdateEmployeeAsync(Employee employee);
        public Task<Employee> DeleteEmployeeAsync(int id);

    }
}
