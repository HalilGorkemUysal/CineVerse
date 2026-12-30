using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieGenreNavigationViewComponent : ViewComponent
    {
        private readonly IGenreService _genreService;

        public MovieGenreNavigationViewComponent(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _genreService.TGetListByFilter(x => x.GenreStatus == true);
            return View(values);
        }
    }
}
