using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
