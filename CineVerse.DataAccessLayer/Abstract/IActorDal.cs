using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IActorDal : IGenericDal<Actor>
    {
        Actor GetActorWithMoviesAndAwardsById(int id);
        List<Actor> GetActorsWithMovies();

        List<Actor> GetActorsWithMoviesAndAwards();
    }
}
