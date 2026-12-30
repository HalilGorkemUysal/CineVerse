using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;

        public AdminMovieController(IMovieService movieService, IGenreService genreService)
        {
            _movieService = movieService;
            _genreService = genreService;
        }

        [HttpGet]
        public IActionResult CreateMovie()
        {
            var genres = _genreService.TGetAll();
            var genreItems = genres.Select(x => new SelectListItem
            {
                Value = x.GenreId.ToString(),
                Text = x.GenreTitle
            }).ToList();

            ViewBag.GenreItems = genreItems;

            return View();
        }

        [HttpPost]
        public IActionResult CreateMovie(Movie movie)
        {
            try
            {
                _movieService.TInsert(movie);
                return RedirectToAction("MovieListWithGenres");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                }

                var genres = _genreService.TGetAll();
                var genreItems = genres.Select(x => new SelectListItem
                {
                    Value = x.GenreId.ToString(),
                    Text = x.GenreTitle
                }).ToList();

                ViewBag.GenreItems = genreItems;

                return View(movie);
            }


        }

        public IActionResult DeleteMovie(int id)
        {
            var value = _movieService.TGetById(id);
            _movieService.TDelete(value);
            return RedirectToAction("MovieListWithGenres");
        }

        [HttpGet]
        public IActionResult UpdateMovie(int id)
        {
            var genres = _genreService.TGetAll();
            var genreItems = genres.Select(x => new SelectListItem
            {
                Value = x.GenreId.ToString(),
                Text = x.GenreTitle
            }).ToList();

            ViewBag.GenreItems = genreItems;

            var movie = _movieService.TGetById(id);

            return View(movie);
        }

        [HttpPost]
        public IActionResult UpdateMovie(Movie movie)
        {
            try
            {
                _movieService.TUpdate(movie);

                return RedirectToAction("MovieListWithGenres");

            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                var genres = _genreService.TGetAll();
                var genreItems = genres.Select(x => new SelectListItem
                {
                    Value = x.GenreId.ToString(),
                    Text = x.GenreTitle
                }).ToList();

                ViewBag.GenreItems = genreItems;
                return View(movie);
            }

        }

        [HttpGet]
        public IActionResult MovieListWithGenres()
        {
            var values = _movieService.TGetAllMoviesWithGenres();

            return View(values);
        }

        [HttpGet]
        public IActionResult MovieDetail(int id)
        {
            var values = _movieService.TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(id);

            return View(values);
        }


        [HttpGet]
        public IActionResult FeatureMovieList()
        {
            var values = _movieService.TGetFeatuerMoviesWithGenres();

            return View(values);
        }

    }
}
