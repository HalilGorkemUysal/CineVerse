using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Concrete
{
    public class AwardManager : IAwardService
    {
        private readonly IAwardDal _dal;
        private readonly IValidator<Award> _validator;
        public AwardManager(IAwardDal dal, IValidator<Award> validator)
        {
            _dal = dal;
            _validator = validator;
        }

        public void TDelete(Award entity)
        {
            _dal.Delete(entity);
        }

        public List<Award> TGetAll()
        {
            return _dal.GetAll();
        }

        public Award TGetAwardsWithMovieAndActorAndDirectorById(int id)
        {
            return _dal.GetAwardsWithMovieAndActorAndDirectorById(id);
        }

        public bool TAwardNameExists(string name)
        {
            return _dal.AwardNameExists(name); 
        }

        public Award TGetById(int id)
        {
            return _dal.GetById(id);
        }

        public List<Award> TGetListByFilter(Expression<Func<Award, bool>> filter)
        {
            return _dal.GetListByFilter(filter);
        }

        public void TInsert(Award entity)
        {
            _validator.ValidateAndThrow(entity);
            CheckAwardNameIsUnique(entity);
            _dal.Insert(entity);
        }

        public void TUpdate(Award entity)
        {
            _validator.ValidateAndThrow(entity);
            CheckAwardNameIsUnique(entity);
            _dal.Update(entity);
        }

        private void CheckAwardNameIsUnique(Award entity)
        {
            entity.AwardName = entity.AwardName.Trim();

            // Eklerken AwardId 0'dır, güncellerken ödülün kendisi hariç tutulur
            if (_dal.AwardNameExists(entity.AwardName, entity.AwardId))
                throw new ValidationException(new[]
                {
            new ValidationFailure("AwardName", "Bu ödül zaten kayıtlı.")
        });
        }
    }
}
