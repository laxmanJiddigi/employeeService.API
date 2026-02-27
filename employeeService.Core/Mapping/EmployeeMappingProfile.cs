using AutoMapper;
using employeeService.Core.DTO;
using employeeService.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace employeeService.Core.Mapping
{
    public class EmployeeMappingProfile:Profile
    {
        public EmployeeMappingProfile()
        {
            CreateMap<EmployeeRequest, Employee>();
            CreateMap<Employee,EmployeeResponse>();
            
        }
    }
}
