using EmployeeManagementApi.Data;
using EmployeeManagementApi.DTOs;
using EmployeeManagementApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Employee> AddEmployee(EmployeeDto dto)
        {
            var employee = new Employee
            {
                Name= dto.Name,
                Email= dto.Email,
                Department= dto.Department,
                Salary = dto.Salary
            };
            await dbContext.Employees.AddAsync(employee);
            await dbContext.SaveChangesAsync();

            return employee;

            //throw new NotImplementedException();
        }

        public async  Task<bool> DeleteEmployee(Guid id)
        {
            var employee = await dbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                return false;
            }

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return true;
            //throw new NotImplementedException();
        }

        public async Task<List<Employee>> GetAllEmployee()
        {
            return await dbContext.Employees.ToListAsync();
            //throw new NotImplementedException();
        }

        public async Task<Employee> GetEmployeeById(Guid id)
        {
            var employee=await dbContext.Employees.FindAsync(id);
            if(employee== null)
            {
                return null;
            }
            return employee;
            //throw new NotImplementedException();
        }

        public async Task<Employee> UpdateEmployee(Guid id, EmployeeDto dto)
        {
            var employee = await dbContext.Employees.FindAsync(id);
            if (employee == null) {
                return null;
              }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;

            await dbContext.SaveChangesAsync();
            return employee;
            

            //throw new NotImplementedException();
        }
    }
}
