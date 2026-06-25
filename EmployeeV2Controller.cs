using Asp.Versioning;
using EmployeeManagementApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]
    public class EmployeeV2Controller : ControllerBase
    {
        private readonly EmployeeService employeeService;

        public EmployeeV2Controller(EmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployee()
        {
            var employee= await employeeService.GetAllEmployee();
            return Ok(new
            {
                Message = "Employee api version 2",
                Data = employee
            });
        }
    }
}
