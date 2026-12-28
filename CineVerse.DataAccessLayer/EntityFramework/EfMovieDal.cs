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
    public class EfMovieDal : GenericRepository<Movie>, IMovieDal
    {
        public EfMovieDal(CineverseContext context) : base(context)
        {

        }

        public List<Movie> GetAllMoviesWithGenres()
        {
            return _context.Movies.Include(x => x.Genre).ToList();
        }

        public List<Movie> GetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id)
        {
            var values = _context.Movies.Where(x => x.MovieId == id)
                .Include(x => x.Genre)
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Actor)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Actor)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Director)
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Director)
                .AsNoTracking()
                .ToList();

            return values;
        }


        public List<Movie> GetFeatuerMoviesWithGenres()
        {
            return _context.Movies.Where(x => x.MovieIsFeatured == true)
                .Include(x => x.Genre).ToList();

        }
    }
}
