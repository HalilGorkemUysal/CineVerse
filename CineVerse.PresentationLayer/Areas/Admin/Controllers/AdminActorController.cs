using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminActorController : Controller
    {
        private readonly IActorService _actorService;
        public AdminActorController(IActorService actorService)
        {
            _actorService = actorService;
        }
        public IActionResult ActorDetail(int id)
        {
            var value = _actorService.TGetActorWithMoviesById(id);
            return View(value);
        }
    }
}
