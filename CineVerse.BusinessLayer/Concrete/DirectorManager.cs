using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.ValidationRules;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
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
    public class DirectorManager : IDirectorService
    {
        private readonly IDirectorDal _dal;
        private readonly IValidator<Director> _validator;
        public DirectorManager(IDirectorDal dal, IValidator<Director> validator)
        {
            _dal = dal;
            _validator = validator;
        }

        public List<Director> TGetDirectorsWithMoviesAndAwards()
        {
            return _dal.GetDirectorsWithMoviesAndAwards();
        }

        public Director? GetDirectorWithMoviesAndAwardsById(int id)
        {
            return _dal.GetDirectorWithMoviesAndAwardsById(id);
        }

        public void TInsert(Director entity)
        {
            _validator.ValidateAndThrow(entity);
            _dal.Insert(entity);
        }

        public void TUpdate(Director entity)
        {
            _validator.ValidateAndThrow(entity);
            _dal.Update(entity);
        }

        public void TDelete(Director entity)
        {
            var director = _dal.GetDirectorWithMoviesAndAwardsById(entity.DirectorId);

            if (director.MovieAwards.Any())
                throw new ValidationException($"Bu yönetmenin {director.MovieAwards.Count} ödül kaydı var. Önce ilgili filmlerin güncelleme sayfasından bu ödülleri kaldırın.");

            _dal.Delete(entity);
        }

        public List<Director> TGetAll()
        {
            return _dal.GetAll();
        }

        public Director TGetById(int id)
        {
            return _dal.GetById(id);
        }

        public List<Director> TGetListByFilter(Expression<Func<Director, bool>> filter)
        {
            return _dal.GetListByFilter(filter);
        }
    }
}
