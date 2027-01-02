using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetAllMoviesWithGenres();

        List<Movie> GetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id);

        List<Movie> GetFeatuerMoviesWithGenres();

        List<Movie> GetTrendingMoviesWithGenres();

        List<Movie> GetWeeklyTopTenMoviesWithGenres();

        List<Movie> GetAllTimeBestMoviesWithGenresByImdb();

        Movie GetEditorsPickMovie();

        List<Movie> GetRecentlyAddedMoviesWithGenres();

        List<Movie> GetMoviesForCatalog();

        List<Movie> GetMoviesByCollection(string collection);

        List<Movie> GetRelatedMovies(int movieId, int? genreId);
        List<Movie> GetOtherMoviesByDirectors(int movieId, List<int> directorIds);


        void UpdateMovieWithCredits(Movie movie);

        List<Movie> GetMoviesForAi();
    }
}
