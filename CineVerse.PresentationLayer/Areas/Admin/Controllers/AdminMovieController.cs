using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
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

        public IActionResult MovieList()
        {
            var values = _movieService.TGetAll();
            return View(values);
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
            movie.MovieCreatedDate = DateTime.Now;
            _movieService.TInsert(movie);

            return RedirectToAction("MovieList");
        }

        public IActionResult DeleteMovie(int id)
        {
            var value = _movieService.TGetById(id);
            _movieService.TDelete(value);
            return RedirectToAction("MovieList");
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

            _movieService.TUpdate(movie);

            return RedirectToAction("MovieList");
        }

        [HttpGet]
        public IActionResult MovieListWithGenres()
        {
            var values = _movieService.TGetAllMoviesWithGenres();

            return View(values);
        }

        [HttpGet]
        public IActionResult MovieListWithFilter()
        {
            var values = _movieService.TGetListByFilter(x => x.MovieStatus == true).ToList();
            var values2 = _movieService.TGetListByFilter(x => x.MovieTitle.Length >= 20).ToList();

            return View(values);
        }

    }
}
