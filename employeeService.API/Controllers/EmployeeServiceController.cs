using employeeService.Core.DTO;
using employeeService.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employeeService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeServiceController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeServiceController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployee()
        {
            var result=await _employeeService.GetAllEmployeeAsync();

            return Ok(result);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeByIdAsync(int id)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployeeAsync(EmployeeRequest employeeRequest)
        {
           var result=await _employeeService.CreateEmployeeAsync(employeeRequest);
            return Ok(result);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeeAsync(int id)
        {
           bool isDeleted=await  _employeeService.DeleteEmployeeAsync(id);
            if (isDeleted)
            {
                return Ok("Employee deleted successfully");
            }
            return Ok("Employee Not found");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployeeAsync(int id,EmployeeRequest employeeRequest)
        {
            bool isUpdated = await _employeeService.UpdateEmployeeAsync(id,employeeRequest);
            if (isUpdated)
            {
                return Ok("Employee details updated");

            }
            return Ok("Employee details not updated");

        }
    }
}
