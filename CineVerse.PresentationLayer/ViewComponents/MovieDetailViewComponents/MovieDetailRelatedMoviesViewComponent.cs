using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieDetailViewComponents
{
    public class MovieDetailRelatedMoviesViewComponent : ViewComponent
    {
        private readonly IMovieService _movieService;

        public MovieDetailRelatedMoviesViewComponent(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke(Movie movie)
        {
            var values = _movieService.TGetRelatedMovies(movie.MovieId, movie.GenreId);
            return View(values);
        }
    }

}
