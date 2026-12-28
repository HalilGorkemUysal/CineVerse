using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetAllMoviesWithGenres();

        List<Movie> GetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id);

        List<Movie> GetFeatuerMoviesWithGenres();
    }
}
