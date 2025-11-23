using Microsoft.AspNetCore.Mvc;
using SimpleInterestApp.Models;

namespace SimpleInterestApp.Controllers
{
    public class InterestController : Controller
    {
        // Display input form
        public IActionResult Index()
        {
            return View();
        }

        // Display result
        [HttpPost]
        public IActionResult Calculate(InterestModel model)
        {
            if (ModelState.IsValid)
            {
                return View("Result", model);
            }
            return View("Index");
        }
    }
}
