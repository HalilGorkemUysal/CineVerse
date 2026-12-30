using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MovieDetail(int id)
        {
            var value = _movieService
            .TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(id)
            .FirstOrDefault(x => x.MovieStatus == true);

            return View(value);
        }
    }
}
