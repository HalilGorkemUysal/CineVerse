using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieExploreCollectionsViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public MovieExploreCollectionsViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.AwardCount = _movieService.TGetMoviesByCollection("award-winning").Count;
            ViewBag.MindBendingCount = _movieService.TGetMoviesByCollection("mind-bending").Count;
            ViewBag.BlockbusterCount = _movieService.TGetMoviesByCollection("weekend-blockbusters").Count;
            ViewBag.ClassicCount = _movieService.TGetMoviesByCollection("timeless-classics").Count;
            return View();
        }
    }
}
