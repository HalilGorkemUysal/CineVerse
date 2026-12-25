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
    public class EfMovieDal : GenericRepository<Movie> , IMovieDal
    {
        public EfMovieDal(CineverseContext context) : base(context)
        {

        }

        public List<Movie> GetAllMoviesWithGenres()
        {
            return _context.Movies.Include(x => x.Genre).ToList();
        }

        public List<Movie> GetMovieWithActorsById(int id)
        {
            var movieWithActors = _context.Movies.Where(x => x.MovieId == id)
                .Include(x => x.MovieActors)
                .ThenInclude(y => y.Actor)
                .AsNoTracking()
                .ToList();

            return movieWithActors;
        }
    }
}
