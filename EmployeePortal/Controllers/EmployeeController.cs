using EmployeePortal.Models;
using EmployeePortal.Services;
using EmployeePortal.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeePortal.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // ================= LIST =================
        [HttpGet]
        public async Task<IActionResult> List(
            string? searchTerm,
            int? departmentId,
            int? employeeTypeId,
            int pageNumber = 1,
            int pageSize = 5)
        {
            var (employees, totalCount) = await _employeeService.GetAllEmployeesAsync(
                searchTerm,
                departmentId,
                employeeTypeId,
                pageNumber,
                pageSize
            );

            var viewModel = new EmployeeListViewModel
            {
                Employees = employees,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Total = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                SearchTerm = searchTerm,
                SelectedDepartmentId = departmentId,
                SelectedEmployeeTypeId = employeeTypeId,
                Departments = await _employeeService.GetAllDepartmentsAsync(),
                EmployeeTypes = await _employeeService.GetAllEmployeeTypesAsync()
            };

            return View(viewModel);
        }

        // ================= CREATE =================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new EmployeeCreateUpdateViewModel
            {
                Departments = await _employeeService.GetAllDepartmentsAsync(),
                EmployeeTypes = await _employeeService.GetAllEmployeeTypesAsync(),
                Designations = new List<Designation>()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateUpdateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    FullName = vm.FullName,
                    Email = vm.Email,
                    DepartmentId = vm.DepartmentId,
                    DesignationId = vm.DesignationId,
                    HireDate = vm.HireDate,
                    DateOfBirth = vm.DateOfBirth,
                    EmployeeTypeId = vm.EmployeeTypeId,
                    Gender = vm.Gender,
                    Salary = vm.Salary
                };

                await _employeeService.AddEmployeeAsync(employee);
                return RedirectToAction("Success", new { id = employee.Id });
            }

            // Reload dropdowns if validation fails
            vm.Departments = await _employeeService.GetAllDepartmentsAsync();
            vm.EmployeeTypes = await _employeeService.GetAllEmployeeTypesAsync();
            vm.Designations = vm.DepartmentId != 0
                ? await _employeeService.GetDesignationsByDepartmentIdAsync(vm.DepartmentId)
                : new List<Designation>();

            return View(vm);
        }

        // ================= UPDATE =================
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();

            var vm = new EmployeeCreateUpdateViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId,
                DesignationId = employee.DesignationId,
                HireDate = employee.HireDate,
                DateOfBirth = employee.DateOfBirth,
                EmployeeTypeId = employee.EmployeeTypeId,
                Gender = employee.Gender,
                Salary = employee.Salary,
                Departments = await _employeeService.GetAllDepartmentsAsync(),
                EmployeeTypes = await _employeeService.GetAllEmployeeTypesAsync(),
                Designations = await _employeeService.GetDesignationsByDepartmentIdAsync(employee.DepartmentId)
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(EmployeeCreateUpdateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    Id = vm.Id!.Value,
                    FullName = vm.FullName,
                    Email = vm.Email,
                    DepartmentId = vm.DepartmentId,
                    DesignationId = vm.DesignationId,
                    HireDate = vm.HireDate,
                    DateOfBirth = vm.DateOfBirth,
                    EmployeeTypeId = vm.EmployeeTypeId,
                    Gender = vm.Gender,
                    Salary = vm.Salary
                };

                await _employeeService.UpdateEmployeeAsync(employee);
                return RedirectToAction("Success", new { id = employee.Id });
            }

            // Reload dropdowns if validation fails
            vm.Departments = await _employeeService.GetAllDepartmentsAsync();
            vm.EmployeeTypes = await _employeeService.GetAllEmployeeTypesAsync();
            vm.Designations = vm.DepartmentId != 0
                ? await _employeeService.GetDesignationsByDepartmentIdAsync(vm.DepartmentId)
                : new List<Designation>();

            return View(vm);
        }

        // ================= DELETE =================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _employeeService.DeleteEmployeeAsync(id);
            return RedirectToAction(nameof(List)); // updated from Index -> List
        }

        // ================= DETAILS =================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // ================= SUCCESS PAGE =================
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // ================= AJAX: GET DESIGNATIONS =================
        [HttpGet]
        public async Task<JsonResult> GetDesignations(int departmentId)
        {
            var designations = await _employeeService.GetDesignationsByDepartmentIdAsync(departmentId);
            var result = designations.Select(d => new { id = d.Id, name = d.Name }).ToList();
            return Json(result);
        }
    }
}
