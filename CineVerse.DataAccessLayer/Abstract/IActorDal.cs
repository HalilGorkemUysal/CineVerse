using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IActorDal : IGenericDal<Actor>
    {
        Actor GetActorWithMoviesById(int id);
        List<Actor> GetActorsWithMovies();
    }
}
