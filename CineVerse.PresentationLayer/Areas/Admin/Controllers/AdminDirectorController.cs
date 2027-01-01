using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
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

        [HttpGet]
        public IActionResult CreateDirector()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateDirector(Director director)
        {
            try
            {
                _service.TInsert(director);
                return RedirectToAction("DirectorList");
            }
            catch (ValidationException ex)
            {
                ModelState.Clear();
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(director);
            }
        }

        [HttpGet]
        public IActionResult UpdateDirector(int id)
        {
            var value = _service.GetDirectorWithMoviesAndAwardsById(id);
            if (value == null)
                return RedirectToAction("DirectorList");

            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDirector(Director director)
        {
            try
            {
                _service.TUpdate(director);
                return RedirectToAction("DirectorDetail", new { id = director.DirectorId });
            }
            catch (ValidationException ex)
            {
                ModelState.Clear();
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(director);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDirector(int id)
        {
            var value = _service.TGetById(id);
            if (value == null)
                return RedirectToAction("DirectorList");

            try
            {
                _service.TDelete(value);
                return RedirectToAction("DirectorList");
            }
            catch (ValidationException ex)
            {
                TempData["DirectorError"] = ex.Message;
                return RedirectToAction("DirectorDetail", new { id });
            }
        }
    }
}
