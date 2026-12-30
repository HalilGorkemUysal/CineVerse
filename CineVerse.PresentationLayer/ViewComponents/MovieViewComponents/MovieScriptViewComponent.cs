using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieScriptViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public MovieScriptViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var collections = new[] { "award-winning", "mind-bending", "weekend-blockbusters", "timeless-classics" };
            ViewBag.CollectionIds = collections.ToDictionary(
                c => c,
            c => _movieService.TGetMoviesByCollection(c).Select(x => x.MovieId.ToString()).ToList());

            var values = _movieService.TGetMoviesForCatalog();
            return View(values);
        }
    }
}
