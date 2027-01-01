using CineVerse.BusinessLayer.Abstract;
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
    public class ActorManager : IActorService
    {
        private readonly IActorDal _actorDal;
        private readonly IValidator<Actor> _validator;
        public ActorManager(IActorDal actorDal, IValidator<Actor> validator)
        {
            _actorDal = actorDal;
            _validator = validator;
        }
        public void TDelete(Actor entity)
        {
            var actor = _actorDal.GetActorWithMoviesAndAwardsById(entity.ActorId);

            if (actor.MovieAwards.Any())
                throw new ValidationException($"Bu aktörün {actor.MovieAwards.Count} ödül kaydı var. Önce ilgili filmlerin güncelleme sayfasından bu ödülleri kaldırın.");

            _actorDal.Delete(entity);
        }

        public List<Actor> TGetActorsWithMovies()
        {
            return _actorDal.GetActorsWithMovies();
        }

        public List<Actor> TGetActorsWithMoviesAndAwards()
        {
            return _actorDal.GetActorsWithMoviesAndAwards();
        }

        public Actor TGetActorWithMoviesAndAwardsById(int id)
        {
            return _actorDal.GetActorWithMoviesAndAwardsById(id);
        }

        public List<Actor> TGetAll()
        {
            return _actorDal.GetAll();
        }

        public Actor TGetById(int id)
        {
            return _actorDal.GetById(id);
        }

        public List<Actor> TGetListByFilter(Expression<Func<Actor, bool>> filter)
        {
            return _actorDal.GetListByFilter(filter);
        }

        public void TInsert(Actor entity)
        {
            _validator.ValidateAndThrow(entity);
            _actorDal.Insert(entity);
        }

        public void TUpdate(Actor entity)
        {
            _validator.ValidateAndThrow(entity);
            _actorDal.Update(entity);
        }
    }
}
