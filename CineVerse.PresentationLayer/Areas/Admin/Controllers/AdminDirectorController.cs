using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminDirectorController : Controller
    {
        private readonly IDirectorService _service;

        public AdminDirectorController(IDirectorService service)
        {
            _service = service;
        }

        public IActionResult DirectorList()
        {
            var values = _service.TGetDirectorsWithMoviesAndAwards();
            return View(values);
        }
        public IActionResult DirectorDetail(int id)
        {
            var value = _service.GetDirectorWithMoviesAndAwardsById(id);
            return View(value);
        }
    }
}
