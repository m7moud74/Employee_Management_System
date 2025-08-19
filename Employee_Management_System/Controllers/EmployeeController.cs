using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Employee_Management_System.Repo;

namespace Employee_Management_System.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IGenericRepo<Employee> _employeeRepo;
        private readonly IGenericRepo<Department> _departmentRepo;
        private readonly IGenericRepo<JobTitle> _jobTitleRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EmployeeController(
            IGenericRepo<Employee> employeeRepo,
            IGenericRepo<Department> departmentRepo,
            IGenericRepo<JobTitle> jobTitleRepo,
            IWebHostEnvironment webHostEnvironment)
        {
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;
            _jobTitleRepo = jobTitleRepo;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult ShowAll(int? departmentId, int? jobTitleId, string searchTerm, int pageNumber = 1)
        {
            int pageSize = 5;

            var employees = _employeeRepo
                                .GetWithIncludes("department", "jobTitle")
                                .AsQueryable();

            if (departmentId.HasValue)
                employees = employees.Where(e => e.DepartmentId == departmentId);

            if (jobTitleId.HasValue)
                employees = employees.Where(e => e.JobTitleId == jobTitleId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                employees = employees.Where(e =>
                    e.FullName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm));
            }

            var totalEmployees = employees.Count();
            var totalPages = (int)Math.Ceiling(totalEmployees / (double)pageSize);

            var paginatedEmployees = employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new EmployeeViewModel
            {
                employees = paginatedEmployees,
                departments = _departmentRepo.GetAll().ToList(),
                jobTitles = _jobTitleRepo.GetAll().ToList(),
                EmployeesCount = totalEmployees,
                AverageSalary = totalEmployees > 0 ? employees.Average(e => e.Salary).ToString("C") : "N/A",
                SelectedDepartmentId = departmentId,
                SelectedJobTitleId = jobTitleId,
                SearchTerm = searchTerm,
                CurrentPage = pageNumber,
                TotalPages = totalPages
            };

            return View(model);
        }

        public IActionResult Add()
        {
            var vm = new EmployeeViewModel
            {
                departments = _departmentRepo.GetAll().ToList(),
                jobTitles = _jobTitleRepo.GetAll().ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(EmployeeViewModel model)
        {
            model.departments = _departmentRepo.GetAll().ToList();
            model.jobTitles = _jobTitleRepo.GetAll().ToList();

            if (!ModelState.IsValid)
                return View("Add", model);

            var employee = new Employee
            {
                FullName = model.FullName,
                Email = model.Email,
                Salary = model.Salary,
                PhoneNumber = model.PhoneNumber,
                HireDate = model.HireDate,
                DepartmentId = model.DepartmentId,
                JobTitleId = model.JobTitleId
            };

            // upload image
            if (model.ImageFile != null)
            {
                string folder = Path.Combine(_webHostEnvironment.WebRootPath, "Emoloyees_Images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                employee.ProfileImagePath = "/Emoloyees_Images/" + fileName;
            }

            _employeeRepo.Add(employee);
            _employeeRepo.Save();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Edit(int id)
        {
            var employee = _employeeRepo.GetById(id);
            if (employee == null) return NotFound();

            var vm = new EmployeeViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                Salary = employee.Salary,
                PhoneNumber = employee.PhoneNumber,
                HireDate = employee.HireDate,
                DepartmentId = employee.DepartmentId,
                JobTitleId = employee.JobTitleId,
                ProfileImagePath = employee.ProfileImagePath,
                departments = _departmentRepo.GetAll().ToList(),
                jobTitles = _jobTitleRepo.GetAll().ToList(),
                EmployeesCount = _employeeRepo.GetAll().Count(),
                AverageSalary = _employeeRepo.GetAll().Average(e => e.Salary).ToString("C")
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EmployeeViewModel model)
        {
            model.departments = _departmentRepo.GetAll().ToList();
            model.jobTitles = _jobTitleRepo.GetAll().ToList();

            if (!ModelState.IsValid)
                return View("Edit", model);

            var employee = _employeeRepo.GetById(model.Id);
            if (employee == null) return NotFound();

            employee.FullName = model.FullName;
            employee.Email = model.Email;
            employee.Salary = model.Salary;
            employee.PhoneNumber = model.PhoneNumber;
            employee.HireDate = model.HireDate;
            employee.DepartmentId = model.DepartmentId;
            employee.JobTitleId = model.JobTitleId;

            // upload new image
            if (model.ImageFile != null)
            {
                // delete old image
                if (!string.IsNullOrEmpty(employee.ProfileImagePath))
                {
                    var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, employee.ProfileImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string folder = Path.Combine(_webHostEnvironment.WebRootPath, "Emoloyees_Images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                employee.ProfileImagePath = "/Emoloyees_Images/" + fileName;
            }

            _employeeRepo.Update(employee);
            _employeeRepo.Save();
            return RedirectToAction("ShowAll");
        }

        public IActionResult Details(int id)
        {
            var employee = _employeeRepo
                .GetWithIncludes("department", "jobTitle")
                .FirstOrDefault(e => e.Id == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            _employeeRepo.Delete(id);
            _employeeRepo.Save();
            return RedirectToAction("ShowAll");
        }
    }
}
