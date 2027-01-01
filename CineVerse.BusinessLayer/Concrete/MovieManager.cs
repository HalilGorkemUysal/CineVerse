using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Helpers;
using CineVerse.BusinessLayer.ValidationRules;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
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
        private readonly IValidator<Movie> _validator;
        public MovieManager(IMovieDal movieDal, IValidator<Movie> validator)
        {
            _movieDal = movieDal;
            _validator = validator;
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
            _validator.ValidateAndThrow(entity);

            entity.MovieSlug = SlugHelper.GenerateSlug(entity.MovieTitle);
            _movieDal.Insert(entity);
        }

        public void TUpdate(Movie entity)
        {
            _validator.ValidateAndThrow(entity);
            _movieDal.Update(entity);
        }

        public List<Movie> TGetFeatuerMoviesWithGenres()
        {
            return _movieDal.GetFeatuerMoviesWithGenres();
        }

        public List<Movie> TGetTrendingMoviesWithGenres()
        {
            return _movieDal.GetTrendingMoviesWithGenres();
        }

        public List<Movie> TGetWeeklyTopTenMoviesWithGenres()
        {
            return _movieDal.GetWeeklyTopTenMoviesWithGenres();
        }

        public List<Movie> TGetAllTimeBestMoviesWithGenresByImdb()
        {
            return _movieDal.GetAllTimeBestMoviesWithGenresByImdb();
        }

        public Movie TGetEditorsPickMovie()
        {
            return _movieDal.GetEditorsPickMovie();
        }

        public List<Movie> TGetRecentlyAddedMoviesWithGenres()
        {
            return _movieDal.GetRecentlyAddedMoviesWithGenres();
        }

        public List<Movie> TGetMoviesForCatalog()
        {
            return _movieDal.GetMoviesForCatalog();
        }

        public List<Movie> TGetMoviesByCollection(string collection)
        {
            return _movieDal.GetMoviesByCollection(collection);
        }

        public List<Movie> TGetRelatedMovies(int movieId, int? genreId)
        {
            return _movieDal.GetRelatedMovies(movieId, genreId);
        }

        public List<Movie> TGetOtherMoviesByDirectors(int movieId, List<int> directorIds)
        {
            return _movieDal.GetOtherMoviesByDirectors(movieId, directorIds);
        }

        public void TUpdateMovieWithCredits(Movie movie)
        {
            _validator.ValidateAndThrow(movie);
            _movieDal.UpdateMovieWithCredits(movie);
        }
    }
}
