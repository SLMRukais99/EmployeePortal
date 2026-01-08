using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters")]

        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage ="Department is Required")]
        public int DepartmentId { get; set; } // Foreign key for Department
        public Department Department { get; set; } = null!; //many employees belong to one department , Holds the department this employee belongs to
    
        [Required(ErrorMessage = "Designation is Required")]
        public int DesignationId { get; set; } // Foreign key for Designation
        public Designation Designation { get; set; } = null!; //many employees belong to one designation , Holds the designation this employee belongs to

        [Required(ErrorMessage ="Hire Date is Required")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Date of Birth is Required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Employee Type is Required")]
        public int EmployeeTypeId { get; set; } // Foreign key for EmployeeType
        public EmployeeType EmployeeType { get; set; } = null!; //many employees belong to one employee type , Holds the employee type this employee belongs to

        [Required(ErrorMessage ="Gender is Required")]
        [StringLength(10, ErrorMessage = "Gender should be male or female")]
        public  string Gender { get; set; } = null!;

        [Required(ErrorMessage ="Salary is Required")]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        [Column(TypeName = "decimal(18,2)")]

        public decimal Salary { get; set; }
      



    }

}
