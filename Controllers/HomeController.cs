using Microsoft.AspNetCore.Mvc;

namespace EncyclopediaApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}