using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeRecentlyAddedViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeRecentlyAddedViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetRecentlyAddedMoviesWithGenres();
            return View(values);
        }
    }
}
