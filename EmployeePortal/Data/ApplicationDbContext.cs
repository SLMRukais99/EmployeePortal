using Microsoft.EntityFrameworkCore;
using EmployeePortal.Models;

namespace EmployeePortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<EmployeeType> EmployeeTypes { get; set; } = null!;
        public DbSet<Designation> Designations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent cascade delete on designation FK
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Designation)
                .WithMany()
                .HasForeignKey(e => e.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed EmployeeTypes
            modelBuilder.Entity<EmployeeType>().HasData(
                new EmployeeType { Id = 1, Name = "Permanent" },
                new EmployeeType { Id = 2, Name = "Temporary" },
                new EmployeeType { Id = 3, Name = "Contract" },
                new EmployeeType { Id = 4, Name = "Intern" }
            );

            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" },
                new Department { Id = 3, Name = "Sales" },
                new Department { Id = 4, Name = "Admin" }
            );

            // Seed Designations
            modelBuilder.Entity<Designation>().HasData(
                new Designation { Id = 1, Name = "Software Engineer", DepartmentId = 1 },
                new Designation { Id = 2, Name = "Senior Software Engineer", DepartmentId = 1 },
                new Designation { Id = 3, Name = "HR Manager", DepartmentId = 2 },
                new Designation { Id = 4, Name = "Recruiter", DepartmentId = 2 },
                new Designation { Id = 5, Name = "Sales Executive", DepartmentId = 3 },
                new Designation { Id = 6, Name = "Sales Manager", DepartmentId = 3 },
                new Designation { Id = 7, Name = "Admin Assistant", DepartmentId = 4 },
                new Designation { Id = 8, Name = "Office Manager", DepartmentId = 4 },
                new Designation { Id = 9, Name = "CTO", DepartmentId = 1 }
            );

            // Seed Employees (Added More Sample Data)
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FullName = "John Doe",
                    Email = "john@gmail.com",
                    DepartmentId = 1,
                    DesignationId = 1,
                    HireDate = DateTime.Parse("2020-01-15"),
                    DateOfBirth = DateTime.Parse("1990-05-20"),
                    EmployeeTypeId = 1,
                    Gender = "Male",
                    Salary = 60000m
                },
                new Employee
                {
                    Id = 2,
                    FullName = "Jane Smith",
                    Email = "smith@gmail.com",
                    DepartmentId = 2,
                    DesignationId = 3,
                    HireDate = DateTime.Parse("2019-03-22"),
                    DateOfBirth = DateTime.Parse("1985-08-12"),
                    EmployeeTypeId = 1,
                    Gender = "Female",
                    Salary = 75000m
                },
                new Employee
                {
                    Id = 3,
                    FullName = "Michael Johnson",
                    Email = "michael.johnson@gmail.com",
                    DepartmentId = 1,
                    DesignationId = 2,
                    HireDate = DateTime.Parse("2021-06-10"),
                    DateOfBirth = DateTime.Parse("1992-11-05"),
                    EmployeeTypeId = 1,
                    Gender = "Male",
                    Salary = 85000m
                },
                new Employee
                {
                    Id = 4,
                    FullName = "Emily Davis",
                    Email = "emily.davis@gmail.com",
                    DepartmentId = 3,
                    DesignationId = 5,
                    HireDate = DateTime.Parse("2022-02-18"),
                    DateOfBirth = DateTime.Parse("1996-03-12"),
                    EmployeeTypeId = 2,
                    Gender = "Female",
                    Salary = 45000m
                },
                new Employee
                {
                    Id = 5,
                    FullName = "David Wilson",
                    Email = "david.wilson@gmail.com",
                    DepartmentId = 4,
                    DesignationId = 7,
                    HireDate = DateTime.Parse("2018-09-05"),
                    DateOfBirth = DateTime.Parse("1988-01-22"),
                    EmployeeTypeId = 3,
                    Gender = "Male",
                    Salary = 40000m
                },
                new Employee
                {
                    Id = 6,
                    FullName = "Sophia Martinez",
                    Email = "sophia.martinez@gmail.com",
                    DepartmentId = 1,
                    DesignationId = 9,
                    HireDate = DateTime.Parse("2015-07-01"),
                    DateOfBirth = DateTime.Parse("1980-10-30"),
                    EmployeeTypeId = 1,
                    Gender = "Female",
                    Salary = 120000m
                }
            );
        }
    }
}
