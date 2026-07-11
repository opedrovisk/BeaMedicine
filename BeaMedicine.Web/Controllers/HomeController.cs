using Microsoft.AspNetCore.Mvc;

namespace BeaMedicine.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
