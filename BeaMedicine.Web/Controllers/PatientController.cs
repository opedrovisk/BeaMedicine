using Microsoft.AspNetCore.Mvc;

namespace BeaMedicine.Web.Controllers
{
    public class PatientController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Schedule()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Reports()
        {
            return View();
        }
    }
}