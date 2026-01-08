namespace EmployeePortal.Models
{
    public class Department  //one department has many employees, one employee belongs to one department
                             //one department has many designations, one designation belongs to one department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public ICollection<Designation>? Designations { get; set; } = new List<Designation>(); //Holds all designations in this department
        public ICollection<Employee>? Employees { get; set; } = new List<Employee>(); //Holds all employees in this department


    }
}
