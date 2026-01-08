using EmployeePortal.Models;
using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.ViewModels
{
    public class EmployeeCreateUpdateViewModel
    {
        public int? Id { get; set; }

        [Display(Name = "Full Name")]

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required")]
        public int DepartmentId { get; set; }

        [Display(Name = "Hire Date")]
        [Required(ErrorMessage = "Hire Date is required")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(EmployeeCreateUpdateViewModel), nameof(ValidateHireDate))]

     
         public DateTime HireDate { get; set; } = DateTime.Today;

       [Display(Name = "Date of Birth")]
       [Required(ErrorMessage = "Date of Birth is required")]
       [DataType(DataType.Date)]
       [CustomValidation(typeof(EmployeeCreateUpdateViewModel), nameof(ValidateDateOfBirth))]
    
        public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-60);

        [Display(Name = "Employee Type")]
        [Required(ErrorMessage = "Employee Type is required")]
  
        public int EmployeeTypeId { get; set; }

        [Display(Name = "Designation")]
        [Required(ErrorMessage = "Designation is required")]
        public int DesignationId { get; set; }


        [Required(ErrorMessage = "Gender is required")]

         public string Gender { get; set; } = null!;
       [Required(ErrorMessage = "Salary is required")]
        [Range(0,double.MaxValue)]

        public decimal Salary { get; set; }

        //for dropdowns list
        public List<Department>? Departments { get; set; }
        public List<EmployeeType>? EmployeeTypes { get; set; }
        public List<Designation>? Designations { get; set; }

        //validation methods
        public static ValidationResult? ValidateHireDate(DateTime hireDate, ValidationContext context)
        {
            if (hireDate == default)
            {
                return new ValidationResult("Hire Date is required.");
            }
            if (hireDate > DateTime.Today)
            {
                return new ValidationResult("Hire Date cannot be in the future.");
            }
            return ValidationResult.Success;
        }
        public static ValidationResult? ValidateDateOfBirth(DateTime dateOfBirth, ValidationContext context)
        {

            if (dateOfBirth == default)
            {
                               return new ValidationResult("Date of Birth is required.");
            }
            var minDob = DateTime.Today.AddYears(-60);
            var maxDob = DateTime.Today.AddYears(-18);

            if(dateOfBirth < minDob || dateOfBirth > maxDob)
            {
                return new ValidationResult("Employee must be between 18 and 60 years old.");
            }

            if (dateOfBirth > DateTime.Today)
            {
                return new ValidationResult("Date of Birth cannot be in the future.");
            }
        
            return ValidationResult.Success;
        }

    }
}
