using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Helpers;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
        private readonly IMovieDal _movieDal;
        public MovieManager(IMovieDal movieDal)
        {
            _movieDal = movieDal;
        }
        public void TDelete(Movie entity)
        {
            _movieDal.Delete(entity);
        }

        public List<Movie> TGetAll()
        {
            return _movieDal.GetAll();
        }

        public List<Movie> TGetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id)
        {
            return _movieDal.GetMovieWithGenresandAwardsAndActorsAndDirectorsById(id);
        }

        public List<Movie> TGetAllMoviesWithGenres()
        {
            return _movieDal.GetAllMoviesWithGenres();
        }

        public Movie TGetById(int id)
        {
            return _movieDal.GetById(id);
        }

        public List<Movie> TGetListByFilter(Expression<Func<Movie, bool>> filter)
        {
            return _movieDal.GetListByFilter(filter);
        }

        public void TInsert(Movie entity)
        {
            entity.MovieSlug = SlugHelper.GenerateSlug(entity.MovieTitle);

            _movieDal.Insert(entity);
        }

        public void TUpdate(Movie entity)
        {
            _movieDal.Update(entity);
        }

        public List<Movie> TGetFeatuerMoviesWithGenres()
        {
            return _movieDal.GetFeatuerMoviesWithGenres();
        }
    }
}
