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
        private readonly IActorService _actorService;
        private readonly IDirectorService _directorService;
        private readonly IAwardService _awardService;

        public AdminMovieController(IMovieService movieService, IGenreService genreService, IAwardService awardService, IDirectorService directorService, IActorService actorService)
        {
            _movieService = movieService;
            _genreService = genreService;
            _awardService = awardService;
            _directorService = directorService;
            _actorService = actorService;
        }

        [HttpGet]
        public IActionResult CreateMovie()
        {
            FillDropdowns();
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

                FillDropdowns();
                return View(movie);
            }
        }

        public IActionResult DeleteMovie(int id)
        {
            var value = _movieService.TGetById(id);
            if (value != null)
                _movieService.TDelete(value);

            return RedirectToAction("MovieListWithGenres");
        }

        [HttpGet]
        public IActionResult UpdateMovie(int id)
        {
            FillDropdowns();
            var movie = _movieService.TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(id).FirstOrDefault();
            return View(movie);
        }

        [HttpPost]
        public IActionResult UpdateMovie(Movie movie)
        {
            try
            {
                _movieService.TUpdateMovieWithCredits(movie);
                return RedirectToAction("MovieListWithGenres");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                FillDropdowns();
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

        private void FillDropdowns()
        {
            ViewBag.GenreItems = _genreService.TGetAll().Select(x => new SelectListItem
            {
                Value = x.GenreId.ToString(),
                Text = x.GenreTitle
            }).ToList();

            ViewBag.ActorItems = _actorService.TGetAll().Select(x => new SelectListItem
            {
                Value = x.ActorId.ToString(),
                Text = x.ActorName + " " + x.ActorSurname
            }).OrderBy(x => x.Text).ToList();

            ViewBag.DirectorItems = _directorService.TGetAll().Select(x => new SelectListItem
            {
                Value = x.DirectorId.ToString(),
                Text = x.FirstName + " " + x.LastName
            }).OrderBy(x => x.Text).ToList();

            ViewBag.AwardItems = _awardService.TGetAll().Select(x => new SelectListItem
            {
                Value = x.AwardId.ToString(),
                Text = x.AwardName
            }).OrderBy(x => x.Text).ToList();
        }

    }
}
