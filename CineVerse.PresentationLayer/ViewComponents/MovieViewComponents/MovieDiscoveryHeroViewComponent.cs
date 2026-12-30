using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieDiscoveryHeroViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;

        public MovieDiscoveryHeroViewComponent(IMovieService movieService, IGenreService genreService)
        {
            _movieService = movieService;
            _genreService = genreService;
        }

        public IViewComponentResult Invoke()
        {
            var movies = _movieService.TGetMoviesForCatalog();
            ViewBag.MovieCount = movies.Count;
            ViewBag.GenreCount = _genreService.TGetListByFilter(x => x.GenreStatus == true).Count;
            ViewBag.CountryCount = movies.Select(x => x.MovieCountry).Distinct().Count();
            return View();
        }
    }
}
