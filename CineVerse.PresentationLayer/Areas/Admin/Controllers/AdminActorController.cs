using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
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
            var value = _actorService.TGetActorWithMoviesAndAwardsById(id);
            return View(value);
        }
        public IActionResult ActorList()
        {
            var value = _actorService.TGetActorsWithMoviesAndAwards();
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateActor()
        {
            return View(new Actor { ActorStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateActor(Actor actor)
        {
            try
            {
                _actorService.TInsert(actor);
                return RedirectToAction("ActorList");
            }
            catch (ValidationException ex)
            {
                ModelState.Clear();
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(actor);
            }
        }

        [HttpGet]
        public IActionResult UpdateActor(int id)
        {
            var value = _actorService.TGetActorWithMoviesAndAwardsById(id);
            if (value == null)
                return RedirectToAction("ActorList");

            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateActor(Actor actor)
        {
            try
            {
                _actorService.TUpdate(actor);
                return RedirectToAction("ActorDetail", new { id = actor.ActorId });
            }
            catch (ValidationException ex)
            {
                ModelState.Clear();
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(actor);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteActor(int id)
        {
            var value = _actorService.TGetById(id);
            if (value == null)
                return RedirectToAction("ActorList");

            try
            {
                _actorService.TDelete(value);
                return RedirectToAction("ActorList");
            }
            catch (ValidationException ex)
            {
                TempData["ActorError"] = ex.Message;
                return RedirectToAction("ActorDetail", new { id });
            }
        }
    }
}
