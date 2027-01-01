using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Concrete;
using CineVerse.BusinessLayer.ValidationRules;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Containers
{
    public static class ServiceRegistration
    {
        public static void AddCineVerseServices(this IServiceCollection services)
        {
            services.AddDbContext<CineverseContext>();

            services.AddScoped<IActorService, ActorManager>();
            services.AddScoped<IActorDal, EfActorDal>();

            services.AddScoped<IGenreService, GenreManager>();
            services.AddScoped<IGenreDal, EfGenreDal>();

            services.AddScoped<IMovieService, MovieManager>();
            services.AddScoped<IMovieDal, EfMovieDal>();

            services.AddScoped<IReviewService, ReviewManager>();
            services.AddScoped<IReviewDal, EfReviewDal>();

            services.AddScoped<IDirectorService, DirectorManager>();
            services.AddScoped<IDirectorDal, EfDirectorDal>();
           
            services.AddScoped<IAwardService, AwardManager>();
            services.AddScoped<IAwardDal, EfAwardDal>();

            services.AddScoped<IValidator<Genre>, GenreValidator>();
            services.AddScoped<IValidator<Award>, AwardValidator>();
            services.AddScoped<IValidator<Movie>, MovieValidator>();
            services.AddScoped<IValidator<Actor>, ActorValidator>();
            services.AddScoped<IValidator<Director>, DirectorValidator>();
        }
    }
}
