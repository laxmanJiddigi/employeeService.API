using AutoMapper;
using employeeService.Core.DTO;
using employeeService.Core.Entities;
using employeeService.Core.RepositoryContracts;
using employeeService.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employeeService.Core.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }
        public async Task<EmployeeResponse> CreateEmployeeAsync(EmployeeRequest employeeRequest)
        {
            if (employeeRequest != null)
            {
                var employee = _mapper.Map<Employee>(employeeRequest);
                var info = await _employeeRepository.CreateEmployeeAsync(employee);
                var result = _mapper.Map<EmployeeResponse>(info);
                return result;
            }
            else
            {
                return new EmployeeResponse();
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var deleteEmployee = await _employeeRepository.DeleteEmployeeAsync(id);

            if (deleteEmployee != null)
            {
                return true;
            }
            return false;
        }

        public async Task<List<EmployeeResponse>> GetAllEmployeeAsync()
        {
            var listOfEmployees = await _employeeRepository.GetAllEmployeeAsync();
            List<EmployeeResponse> result = _mapper.Map<List<EmployeeResponse>>(listOfEmployees);
            return result;

        }

        public async Task<EmployeeResponse> GetEmployeeByIdAsync(int id)
        {
            if (id != 0)
            {
                var result = await _employeeRepository.GetByIdAsync(id);
                return _mapper.Map<EmployeeResponse>(result);

            }
            else
            {
                return new EmployeeResponse();
            }
        }

        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeRequest employeeRequest)
        {
            var employee = _mapper.Map<Employee>(employeeRequest);
            employee.EmployeeId = id;
            var result = await _employeeRepository.UpdateEmployeeAsync(employee);
            if (result != null)
            {
                return true;
            }
            return false;
        }
    }
}
