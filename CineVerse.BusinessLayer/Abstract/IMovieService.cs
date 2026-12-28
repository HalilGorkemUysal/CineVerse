using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        List<Movie> TGetAllMoviesWithGenres();
        List<Movie> TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id);
        List<Movie> TGetFeatuerMoviesWithGenres();
    }
}
