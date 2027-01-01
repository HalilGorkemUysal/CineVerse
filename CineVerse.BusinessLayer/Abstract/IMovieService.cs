using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        List<Movie> TGetAllMoviesWithGenres();
        List<Movie> TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id);
        List<Movie> TGetFeatuerMoviesWithGenres();

        List<Movie> TGetTrendingMoviesWithGenres();

        List<Movie> TGetWeeklyTopTenMoviesWithGenres();

        List<Movie> TGetAllTimeBestMoviesWithGenresByImdb();
        Movie TGetEditorsPickMovie();
        List<Movie> TGetRecentlyAddedMoviesWithGenres();
        List<Movie> TGetMoviesForCatalog();

        List<Movie> TGetMoviesByCollection(string collection);

        List<Movie> TGetRelatedMovies(int movieId, int? genreId);
        List<Movie> TGetOtherMoviesByDirectors(int movieId, List<int> directorIds);

        void TUpdateMovieWithCredits(Movie movie);
    }
}
