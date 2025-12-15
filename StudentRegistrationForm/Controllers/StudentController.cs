using Microsoft.AspNetCore.Mvc;
using StudentRegistrationForm.Models;
using StudentRegistrationForm.Repositories;

namespace StudentRegistrationForm.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepo _repo;
        public StudentController(IStudentRepo repo)
        {
            _repo = repo;

        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var Students = await _repo.GetAllAsync();

            return View(Students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            await _repo.CreateAsync(student);

            TempData["ToastMessage"] = "Student created successfully!";
            TempData["ToastType"] = "success";

            return RedirectToAction("Index");


        }

       
        public async Task<IActionResult> Edit(int id)
        {
            var student =await _repo.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            if(!(ModelState.IsValid))
            {
                return View(student);
            }

            await _repo.UpdateAsync(student);
            TempData["ToastMessage"] = "Student Updated successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");
        }

        [HttpGet,ActionName("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        public async Task<IActionResult> DeleteConfirmed(int  id)
        {
            await _repo.DeleteAsync(id);

            TempData["ToastMessage"] = "Student deleted successfully!";
            TempData["ToastType"] = "danger";
            return RedirectToAction(nameof(Index));
        }



    }
}
