using Employee_Management_System.Models;
using Employee_Management_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Employee_Management_System.Repo;

namespace Employee_Management_System.Controllers
{
    public class JobTitleController : Controller
    {
        private readonly IGenericRepo<JobTitle> _jobTitleRepo;

        public JobTitleController(IGenericRepo<JobTitle> jobTitleRepo)
        {
            _jobTitleRepo = jobTitleRepo;
        }

        public IActionResult ShowAll(int page = 1, int pageSize = 5, string searchTerm = "")
        {
            var jobTitles = _jobTitleRepo.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                jobTitles = jobTitles.Where(j => j.Title.Contains(searchTerm));

            int totalJobTitles = jobTitles.Count();
            int totalPages = (int)Math.Ceiling(totalJobTitles / (double)pageSize);

            var paginated = jobTitles
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(j => new jobTitleViewModelcs
                {
                    Id = j.Id,
                    Title = j.Title,
                    EmployeeCount = j.Employees == null ? 0 : j.Employees.Count
                })
                .ToList();


            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewData["SearchTerm"] = searchTerm;

            return View("ShowAll", paginated);
        }

        public IActionResult Details(int id)
        {
            var jobTitle = _jobTitleRepo.GetWithIncludes("Employees")
                                        .FirstOrDefault(j => j.Id == id);

            if (jobTitle == null) return NotFound();

            ViewBag.EmployeeCount = jobTitle.Employees?.Count ?? 0;
            return View(jobTitle);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(JobTitle jobTitle)
        {
            if (!ModelState.IsValid)
                return View("Add", jobTitle);

            bool exists = _jobTitleRepo.GetAll().Any(j => j.Title == jobTitle.Title);
            if (exists)
            {
                ModelState.AddModelError("", "This job title already exists.");
                return View("Add", jobTitle);
            }

            _jobTitleRepo.Add(jobTitle);
            _jobTitleRepo.Save();


            return RedirectToAction("ShowAll");
        }

        public IActionResult Edit(int id)
        {
            var jobTitle = _jobTitleRepo.GetById(id);
            if (jobTitle == null)
                return NotFound();

            return View(jobTitle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(JobTitle jobTitle)
        {
            if (!ModelState.IsValid)
                return View("Edit", jobTitle);

            var existing = _jobTitleRepo.GetById(jobTitle.Id);
            if (existing == null)
                return NotFound();

            existing.Title = jobTitle.Title;
            _jobTitleRepo.Update(existing);
            _jobTitleRepo.Save();

            return RedirectToAction("ShowAll");
        }

        public IActionResult Delete(int id)
        {
            _jobTitleRepo.Delete(id);
            _jobTitleRepo.Save();
            return RedirectToAction("ShowAll");
        }
    }
}
