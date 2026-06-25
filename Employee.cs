namespace EmployeeManagementApi.Model
{
    public class Employee
    {
        public Guid EmployeeId {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }

    }
}
