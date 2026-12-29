using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
