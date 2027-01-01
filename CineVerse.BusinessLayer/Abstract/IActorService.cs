using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IActorService : IGenericService<Actor>
    {
        Actor TGetActorWithMoviesAndAwardsById(int id);
        List<Actor> TGetActorsWithMovies();

        List<Actor> TGetActorsWithMoviesAndAwards();
    }
}
