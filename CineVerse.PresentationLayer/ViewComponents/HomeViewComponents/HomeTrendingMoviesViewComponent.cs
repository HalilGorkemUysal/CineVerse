using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeTrendingMoviesViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeTrendingMoviesViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetTrendingMoviesWithGenres();
            return View(values);
        }
    }
}
