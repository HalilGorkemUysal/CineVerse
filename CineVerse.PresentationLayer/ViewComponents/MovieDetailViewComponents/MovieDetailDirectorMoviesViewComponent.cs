using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieDetailViewComponents
{
    public class MovieDetailDirectorMoviesViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public MovieDetailDirectorMoviesViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke(Movie movie)
        {
            var directorIds = movie.MovieDirectors.Select(x => x.DirectorId).ToList();
            ViewBag.Directors = movie.MovieDirectors.Select(x => x.Director).ToList();

            var values = _movieService.TGetOtherMoviesByDirectors(movie.MovieId, directorIds);
            return View(values);
        }
    }
}
