using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeTopTenThisWeekMoviesViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeTopTenThisWeekMoviesViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetWeeklyTopTenMoviesWithGenres();
            return View(values);
        }
    }
}
