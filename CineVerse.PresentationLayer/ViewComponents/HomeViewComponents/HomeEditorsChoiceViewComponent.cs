using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeEditorsChoiceViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public HomeEditorsChoiceViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var value = _movieService.TGetEditorsPickMovie();
            return View(value);
        }
    }
}
