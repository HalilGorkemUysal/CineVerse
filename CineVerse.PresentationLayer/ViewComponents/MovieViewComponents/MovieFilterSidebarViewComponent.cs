using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieFilterSidebarViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;
        public MovieFilterSidebarViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }
        public IViewComponentResult Invoke()
        {
            var values = _movieService.TGetAllMoviesWithGenres();
            return View(values);
        }
    }
}
