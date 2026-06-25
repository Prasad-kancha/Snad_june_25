using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApi.DTOs
{
    public class EmployeeDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage ="enter email only")]
        public string Email { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(10000,double.MaxValue)]
        public decimal Salary { get; set; }
    }
}
