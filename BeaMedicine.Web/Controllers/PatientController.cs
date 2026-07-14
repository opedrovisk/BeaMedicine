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
    }
}