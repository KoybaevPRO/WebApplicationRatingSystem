using Microsoft.AspNetCore.Mvc;
using WebApplicationRatingSystem.Models;
using WebApplicationRatingSystem.Repositories;

namespace WebApplicationRatingSystem.Controllers
{
    public class RatingController : Controller
    {
        private readonly IStudentRepository _repo;

        public RatingController(IStudentRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View(_repo.GetAll());
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            _repo.ToggleStatus(id);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new Student());
            }
            var student = _repo.GetById(id.Value);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        public IActionResult Save(int? id, Student student)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", student);
            }

            if (id == null || id == 0)
            {
                _repo.Add(student);
            }
            else
            {
                _repo.Update(student);
            }

            return RedirectToAction("Index");
        }
    }
}