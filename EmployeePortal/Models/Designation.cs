namespace EmployeePortal.Models
{
    public class Designation // one designation has many employees, one employee belongs to one designation
                             // one designation belongs to one department, one department has many designations
                             
    {

        public int Id { get; set; }
                public string Name { get; set; } = null!;
     
        // Foreign key for Department
        public int DepartmentId { get; set; }    

        public Department Department { get; set; } = null!; //many designations belong to one department , Holds the department this designation belongs to

        public bool IsActive { get; set; }
    }
}
