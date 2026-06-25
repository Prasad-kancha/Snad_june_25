using Asp.Versioning;
using EmployeeManagementApi.DTOs;
using EmployeeManagementApi.Model;
using EmployeeManagementApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class EmployeeV1Controller : ControllerBase
    {
        private readonly IEmployeeService employeeService;
        private readonly ILogger<EmployeeV1Controller> logger;

        public EmployeeV1Controller(IEmployeeService employeeService,ILogger<EmployeeV1Controller> logger)
        {
            this.employeeService = employeeService;
            this.logger= logger;
        }


        [HttpPost]
        public async Task<IActionResult>
            AddEmployee(EmployeeDto dto)
        {
            logger.LogInformation(
                "Creating employee");

            var employee =
                await employeeService.AddEmployee(dto);

            return Created("", employee);
        }

        [HttpGet]

        public async Task<IActionResult> GetAllEmployee()
        {
            logger.LogInformation("fetch all information");

            var employee=await employeeService.GetAllEmployee();
            return Ok(employee);
        }

        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            logger.LogInformation("fetch by id ");

            var employee = await employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                logger.LogWarning($"employee not found");
                return NotFound("not found");
            }
            return Ok(employee);
        }

        [HttpPut("{id:guid}")]

        public async Task<IActionResult> UpdateEmployee(Guid id,EmployeeDto dto)
        {
            logger.LogInformation("updateing the info ");

            var employee = await employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                logger.LogWarning($"employee not found");
                return NotFound("not found");
            }


            return Ok(employee);
        }

        [HttpDelete("{id:guid}")]

        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            logger.LogInformation("deleting the info ");

            var delete = await employeeService.DeleteEmployee(id);

            if (!delete )
            {
                logger.LogWarning($"employee not found");
                return NotFound("not found");
            }


            return Ok(delete);
        }
    }
}
