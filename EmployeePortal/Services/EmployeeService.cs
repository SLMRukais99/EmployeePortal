

using EmployeePortal.Data;
using EmployeePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Services
{
    public class EmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        //Employee Crud <ethods - adjust to fk usage

        public async Task<(List<Employee>, int TotalCount)> GetAllEmployeesAsync(
            String? searchTerm,
            int? departmentId,
            int? employeeTypeId,
            int pageNumber,
            int pageSize
            )
        {
           var query = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeType)
                .Include(e => e.Designation)
         
                .AsQueryable();

            if(!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.FullName.Contains(searchTerm));
            }
            if(departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }
            if(employeeTypeId.HasValue && employeeTypeId.Value > 0)
            {
                query = query.Where(e => e.EmployeeTypeId == employeeTypeId.Value);
            }

            var totalCount = await query.CountAsync();
            var employees = await query
                .OrderBy(e => e.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
            return (employees, totalCount);
        }
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeType)
                .Include(e => e.Designation)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        //create employee
        public async Task AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        //update employee
        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified; //why veramari use panranka?
            await _context.SaveChangesAsync();
        }

        //delete employee
        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        //Master Table retrieval
        public async Task<List<Department>> GetAllDepartmentsAsync()
        {
            return await _context.Departments.AsNoTracking().ToListAsync();
        }

        public async Task<List<EmployeeType>> GetAllEmployeeTypesAsync()
        {
            return await _context.EmployeeTypes.AsNoTracking().ToListAsync();
        }

        public async Task<List<Designation>> GetAllDesignationsAsync()
        {
            return await _context.Designations.AsNoTracking().ToListAsync();
        }
        public async Task<List<Designation>> GetDesignationsByDepartmentIdAsync(int departmentId)
        {
            return await _context.Designations
                .Where(d => d.DepartmentId == departmentId)
                .AsNoTracking()
                .ToListAsync();
        }
        
    }
}
