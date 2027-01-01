using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfActorDal : GenericRepository<Actor>, IActorDal
    {
        public EfActorDal(CineverseContext context) : base(context)
        {

        }

        public Actor GetActorWithMoviesAndAwardsById(int id)
        {
            var actor = _context.Actors.Where(x => x.ActorId == id)
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Movie)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Movie)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .AsNoTracking()
                .FirstOrDefault();

            return actor;
        }

        public List<Actor> GetActorsWithMovies()
        {
            var values = _context.Actors
                .Include(x => x.MovieActors)
                .ThenInclude(y => y.Movie)
                .AsNoTracking()
                .ToList();

            return values;
        }

        public List<Actor> GetActorsWithMoviesAndAwards()
        {
            var actors = _context.Actors
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Movie)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Movie)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .AsNoTracking()
                .ToList();

            return actors;
        }

    }
}
