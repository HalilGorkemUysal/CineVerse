using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfGenreDal : GenericRepository<Genre>, IGenreDal
    {
        public EfGenreDal(CineverseContext context) : base(context)
        {          
        }

        public void ActivateGenreStatus(int id)
        {
            var genre = _context.Genres.Where(x => x.GenreId == id).FirstOrDefault();
            genre.GenreStatus = true;
            _context.SaveChanges();
        }

        public void DeactivateGenreStatus(int id)
        {
            var genre = _context.Genres.Where(x => x.GenreId == id).FirstOrDefault();
            genre.GenreStatus = false;
            _context.SaveChanges();
        }
    }
}
