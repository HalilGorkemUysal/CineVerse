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

        //public List<Movie> GetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id)
        //{
        //    var values = _context.Movies.Where(x => x.MovieId == id)
        //        .Include(x => x.Genre)
        //        .Include(x => x.MovieActors)
        //            .ThenInclude(y => y.Actor)
        //        .Include(x => x.MovieAwards)
        //            .ThenInclude(y => y.Actor)
        //        .Include(x => x.MovieAwards)
        //            .ThenInclude(y => y.Award)
        //        .Include(x => x.MovieAwards)
        //            .ThenInclude(y => y.Director)
        //        .Include(x => x.MovieDirectors)
        //            .ThenInclude(y => y.Director)
        //        .AsNoTracking()
        //        .ToList();

        //    return values;
        //}
        public List<Movie> GetMovieWithGenresandAwardsAndActorsAndDirectorsById(int id)
        {
            var values = _context.Movies.Where(x => x.MovieId == id)
                .Include(x => x.Genre)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Actor)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Director)
                // Oyuncunun filmleri ve ödülleri
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Actor)
                        .ThenInclude(z => z.MovieActors)
                            .ThenInclude(t => t.Movie)
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Actor)
                        .ThenInclude(z => z.MovieAwards)
                            .ThenInclude(t => t.Award)
                .Include(x => x.MovieActors)
                    .ThenInclude(y => y.Actor)
                        .ThenInclude(z => z.MovieAwards)
                            .ThenInclude(t => t.Movie)
                // Yönetmenin filmleri ve ödülleri
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Director)
                        .ThenInclude(z => z.MovieDirectors)
                            .ThenInclude(t => t.Movie)
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Director)
                        .ThenInclude(z => z.MovieAwards)
                            .ThenInclude(t => t.Award)
                .Include(x => x.MovieDirectors)
                    .ThenInclude(y => y.Director)
                        .ThenInclude(z => z.MovieAwards)
                            .ThenInclude(t => t.Movie)
                .AsNoTrackingWithIdentityResolution()
                .AsSplitQuery()
                .ToList();

            return values;
        }


        public List<Movie> GetFeatuerMoviesWithGenres()
        {
            return _context.Movies.Where(x => x.MovieStatus == true && x.MovieIsFeatured == true)
                .Include(x => x.Genre).ToList();

        }

        public List<Movie> GetTrendingMoviesWithGenres()
        {
            return _context.Movies.Where(x => x.MovieStatus == true && x.MovieIsTrending == true && x.MovieTrendingOrder != null)
                .Include(x => x.Genre)
                .OrderBy(x => x.MovieTrendingOrder)
                .Take(10)
                .ToList();
        }

        public List<Movie> GetWeeklyTopTenMoviesWithGenres()
        {
            return _context.Movies.Where(x => x.MovieStatus == true && x.MovieIsWeeklyTop10 == true)
                .Include(x => x.Genre)
                .OrderBy(x => x.MovieWeeklyTop10Order)
                .Take(10)
                .ToList();
        }

        public List<Movie> GetAllTimeBestMoviesWithGenresByImdb()
        {
            var values = _context.Movies.Where(x => x.MovieStatus == true)
                        .Include(x => x.Genre)
                        .OrderByDescending(x => x.MovieImdbRating)
                        .Take(10)
                        .ToList();

            return values;
        }

        public Movie GetEditorsPickMovie()
        {
            var value = _context.Movies.Where(x => x.MovieStatus == true && x.MovieIsEditorsPick == true)
                .Include(x => x.Genre)
                .Include(x => x.MovieAwards)
                    .ThenInclude(y => y.Award)
                .FirstOrDefault();

            return value;
        }

        public List<Movie> GetRecentlyAddedMoviesWithGenres()
        {
            var value = _context.Movies.Where(x => x.MovieStatus == true)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieCreatedDate)
                .Take(10)
                .ToList();

            return value;
        }

        public List<Movie> GetMoviesForCatalog()
        {
            return _context.Movies
                .Include(x => x.Genre)
                .Include(x => x.MovieDirectors).ThenInclude(x => x.Director)
                .Include(x => x.MovieAwards)
                .Where(x => x.MovieStatus == true)
                .ToList();
        }

        public List<Movie> GetMoviesByCollection(string collection)
        {
            var query = _context.Movies.Where(x => x.MovieStatus == true);

            switch (collection)
            {
                case "award-winning":
                    query = query.Where(x => x.MovieAwards.Any());
                    break;
                case "mind-bending":
                    query = query.Where(x => x.MovieIsMindBending == true);
                    break;
                case "weekend-blockbusters":
                    query = query.Where(x => x.MovieBoxOffice >= 1000000000);
                    break;
                case "timeless-classics":
                    query = query.Where(x => x.MovieReleaseDate.Year < 2000 && x.MovieImdbRating >= 8);
                    break;
            }

            return query.ToList();
        }

        public List<Movie> GetRelatedMovies(int movieId, int? genreId)
        {
            return _context.Movies
                .Include(x => x.Genre)
                .Where(x => x.MovieStatus == true && x.MovieId != movieId && x.GenreId == genreId)
                .OrderByDescending(x => x.MovieImdbRating)
                .Take(12)
                .ToList();
        }

        public List<Movie> GetOtherMoviesByDirectors(int movieId, List<int> directorIds)
        {
            return _context.Movies
                .Include(x => x.Genre)
                .Where(x => x.MovieStatus == true && x.MovieId != movieId
                    && x.MovieDirectors.Any(y => directorIds.Contains(y.DirectorId)))
                .OrderByDescending(x => x.MovieReleaseDate)
                .ToList();
        }

        public void UpdateMovieWithCredits(Movie movie)
        {
            // Formda kalan kayıtların id'leri
            var actorIds = (movie.MovieActors ?? new List<MovieActor>()).Select(x => x.MovieActorId).ToList();
            var directorIds = (movie.MovieDirectors ?? new List<MovieDirector>()).Select(x => x.MovieDirectorId).ToList();
            var awardIds = (movie.MovieAwards ?? new List<MovieAward>()).Select(x => x.MovieAwardId).ToList();

            // Film ve eski satırlar güncellenir, id'si 0 olan yeni satırlar eklenir
            _context.Movies.Update(movie);

            // Formdan çıkarılan satırlar silinir
            var removedActors = _context.Set<MovieActor>()
                .Where(x => x.MovieId == movie.MovieId && !actorIds.Contains(x.MovieActorId)).ToList();
            var removedDirectors = _context.Set<MovieDirector>()
                .Where(x => x.MovieId == movie.MovieId && !directorIds.Contains(x.MovieDirectorId)).ToList();
            var removedAwards = _context.Set<MovieAward>()
                .Where(x => x.MovieId == movie.MovieId && !awardIds.Contains(x.MovieAwardId)).ToList();

            _context.RemoveRange(removedActors);
            _context.RemoveRange(removedDirectors);
            _context.RemoveRange(removedAwards);

            _context.SaveChanges();
        }
    }
}
