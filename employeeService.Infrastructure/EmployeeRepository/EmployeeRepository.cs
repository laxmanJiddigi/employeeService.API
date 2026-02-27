using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using employeeService.Core.Entities;
using employeeService.Core.RepositoryContracts;
using employeeService.Infrastructure.EmployeeDbcontext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace employeeService.Infrastructure.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _employeeDbContext;
      
        public EmployeeRepository(EmployeeDbContext employeeDbContext)
        {
            _employeeDbContext= employeeDbContext;
        }
        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {

            var info = _employeeDbContext.Employees.Add(employee);
             _employeeDbContext.SaveChanges();
            if (info != null)
            {
                return info.Entity;
            }
            else
            {
                return new Employee();
            }
                
        }

        public async Task<Employee> DeleteEmployeeAsync(int id)
        {
            if (id != 0)
            {
                Employee? employee =await _employeeDbContext.Employees.FirstOrDefaultAsync(x => x.EmployeeId == id);

                if (employee != null)
                {
                    _employeeDbContext.Employees.Remove(employee);
                   await _employeeDbContext.SaveChangesAsync();
                    return employee;
                }
                else
                {
                    return new Employee();
                }
               
            }
            else
            {
                return new Employee();
            }
            
        }
       

        public async Task<List<Employee>> GetAllEmployeeAsync()
        {
            var listOfEmployees=await _employeeDbContext.Employees.ToListAsync();
            return listOfEmployees;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var info=_employeeDbContext.Employees;
            return info.FirstOrDefault();
        }

        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
          Employee? updateEmployee=await  _employeeDbContext.Employees.FirstOrDefaultAsync(x=>x.EmployeeId==employee.EmployeeId);
            if(updateEmployee != null)
            {
                updateEmployee.EmployeeName= employee.EmployeeName;
                updateEmployee.EmployeeAge= employee.EmployeeAge;
                updateEmployee.EmployeeSalary= employee.EmployeeSalary;
                await _employeeDbContext.SaveChangesAsync();
                return updateEmployee;
            }
            return new Employee();
           
        }
    }
}
