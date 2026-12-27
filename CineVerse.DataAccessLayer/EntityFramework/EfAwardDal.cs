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
    public class EfAwardDal : GenericRepository<Award>, IAwardDal
    {
        public EfAwardDal(CineverseContext context) : base(context)
        {

        }

        public Award GetAwardsWithMovieAndActorAndDirectorById(int id)
        {
            var values = _context.Awards.Where(x => x.AwardId == id)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Movie)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Actor)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Director)
                    .AsNoTracking()
                    .FirstOrDefault();


            return values;
        }

        public bool AwardNameExists(string awardName, int excludedId = 0)
        {
            var name = awardName.Replace(" ", "");

            return _context.Awards.Any(x =>
       x.AwardId != excludedId &&
       EF.Functions.Collate(x.AwardName.Replace(" ", ""), "Turkish_CI_AS") == name);
        }

    }
}
