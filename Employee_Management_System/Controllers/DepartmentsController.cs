using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Employee_Management_System.Repo;

namespace Employee_Management_System.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly IGenericRepo<Employee> _employeeRepo;
        private readonly IGenericRepo<Department> _departmentRepo;

        public DepartmentsController(IGenericRepo<Employee> emprepo,
                                     IGenericRepo<Department> deprepo)
        {
            _employeeRepo = emprepo;
            _departmentRepo = deprepo;
        }

        public IActionResult ShowAll(string searchTerm, int pageNumber = 1)
        {
            int pageSize = 5;

            // Include Employees (dynamic include)
            var departments = _departmentRepo
                .GetWithIncludes(d => d.Employees)
                .ToList();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                departments = departments
                    .Where(d => d.Name.Contains(searchTerm))
                    .ToList();
            }

            int totalDepartments = departments.Count();

            var pagedDepartments = departments
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DepartmentWithEmployeeCountViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    EmployeeCount = d.Employees.Count
                })
                .ToList();

            ViewData["CurrentPage"] = pageNumber;
            ViewData["TotalPages"] = (int)Math.Ceiling(totalDepartments / (double)pageSize);
            ViewData["SearchTerm"] = searchTerm;

            return View(pagedDepartments);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["Title"] = "Add Department";
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Department department)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Add Department";
                return View("Add", department);
            }

            // Check if department name exists
            var exists = _departmentRepo
                .GetAll()
                .Any(d => d.Name == department.Name);

            if (exists)
            {
                ModelState.AddModelError("", "This Department title already exists.");
                return View("Add", department);
            }

            _departmentRepo.Add(department);
            return RedirectToAction("ShowAll");
        }

        public IActionResult Edit(int id)
        {
            var department = _departmentRepo.GetById(id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _departmentRepo.Update(department);
            return RedirectToAction("ShowAll");
        }

        public IActionResult Details(int id)
        {
            // Using GenericRepo include
            var department = _departmentRepo
      .GetWithIncludes("Employees.jobTitle")
      .FirstOrDefault(d => d.Id == id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        public IActionResult Delete(int id)
        {
            var department = _departmentRepo.GetById(id);
            if (department == null)
                return NotFound();

            _departmentRepo.Delete(id);
            return RedirectToAction("ShowAll");
        }
    }
}
