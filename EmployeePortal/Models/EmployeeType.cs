namespace EmployeePortal.Models
{
    public class EmployeeType // one employee type has many employees, one employee belongs to one employee type
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; }

        public List<Employee>? Employees { get; set; }
    }
}
