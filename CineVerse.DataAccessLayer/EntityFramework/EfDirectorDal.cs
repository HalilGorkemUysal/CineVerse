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
    public class EfDirectorDal : GenericRepository<Director>, IDirectorDal
    {
        public EfDirectorDal(CineverseContext context) : base(context)
        {
            
        }

        public List<Director> GetDirectorsWithMoviesAndAwards()
        {
            var values = _context.Directors
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Movie)
                .AsNoTracking().ToList();

            return values;
        }

        public Director? GetDirectorWithMoviesAndAwardsById(int id)
        {
            var value = _context.Directors
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Movie)
                .AsNoTracking().FirstOrDefault(x => x.DirectorId == id);

            return value;
        }
    }
}
