using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeBrowseGenresViewComponent : ViewComponent
    {
        private readonly IGenreService _genreService;

        public HomeBrowseGenresViewComponent(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _genreService.TGetAll();
            return View(values);
        }
    }
}
