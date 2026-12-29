using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeAllTimeBestMoviesViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeAllTimeBestMoviesViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetAllTimeBestMoviesWithGenresByImdb();
            return View(values);
        }
    }
}
