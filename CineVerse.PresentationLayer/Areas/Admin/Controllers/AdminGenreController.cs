using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminGenreController : Controller
    {
        private readonly IGenreService _genreService;

        public AdminGenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public IActionResult GenreList()
        {
            var values = _genreService.TGetAll();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateGenre()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateGenre(Genre genre)
        {
            try
            {
                _genreService.TInsert(genre);
                return RedirectToAction("CategoryList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return View(genre);
            }
        }

        [HttpGet]
        public IActionResult DeleteGenre(int id)
        {
            var value = _genreService.TGetById(id);
            _genreService.TDelete(value);
            return RedirectToAction("GenreList");
        }

        [HttpGet]
        public IActionResult UpdateGenre(int id)
        {
            var value = _genreService.TGetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateGenre(Genre genre)
        {
            _genreService.TUpdate(genre);
            return RedirectToAction("GenreList");
        }

        [HttpGet]
        public IActionResult DeactivateGenre(int id)
        {
            _genreService.TDeactivateGenreStatus(id);
            return RedirectToAction("GenreList");
        }

        [HttpGet]
        public IActionResult ActivateGenre(int id)
        {
            _genreService.TActivateGenreStatus(id);
            return RedirectToAction("GenreList");
        }
    }
}
