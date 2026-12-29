using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeHeroSliderViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeHeroSliderViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetFeatuerMoviesWithGenres();

            return View(values);
        }
    }
}
