using EmployeeManagementApi.DTOs;
using EmployeeManagementApi.Model;

namespace EmployeeManagementApi.Services
{
    public interface IEmployeeService
    {
        Task<Employee> AddEmployee(EmployeeDto dto);

        Task<List<Employee>> GetAllEmployee();
        Task<Employee> GetEmployeeById(Guid id);

        Task<Employee> UpdateEmployee(Guid id, EmployeeDto dto);

        Task<bool> DeleteEmployee(Guid id);

    }
}
