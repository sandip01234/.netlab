using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers
{
    public class StudentController : Controller
    {
        // GET: Show the form
        public IActionResult Index()
        {
            return View();
        }

        // POST: Receive data and display
        [HttpPost]
        public IActionResult Display(Student student)
        {
            if (ModelState.IsValid)
            {
                return View(student); // pass the student model to Display view
            }

            // If validation fails, show the form again with validation messages
            return View("Index", student);
        }
    }
}
