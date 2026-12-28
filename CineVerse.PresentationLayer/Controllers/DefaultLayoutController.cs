using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class DefaultLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
