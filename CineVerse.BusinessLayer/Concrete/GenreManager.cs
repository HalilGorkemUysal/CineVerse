using CineVerse.BusinessLayer.Abstract;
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
    public class GenreManager : IGenreService
    {
        private readonly IGenreDal _genreDal;
        private readonly IValidator<Genre> _validator;

        public GenreManager(IGenreDal genreDal, IValidator<Genre> validator)
        {
            _genreDal = genreDal;
            _validator = validator;
        }

        public void TActivateGenreStatus(int id)
        {
            _genreDal.ActivateGenreStatus(id);
        }

        public void TDeactivateGenreStatus(int id)
        {
            _genreDal.DeactivateGenreStatus(id);
        }

        public void TDelete(Genre entity)
        {
            _genreDal.Delete(entity);
        }

        public List<Genre> TGetAll()
        {
            return _genreDal.GetAll();
        }

        public Genre TGetById(int id)
        {
            return _genreDal.GetById(id);
        }

        public List<Genre> TGetListByFilter(Expression<Func<Genre, bool>> filter)
        {
            return _genreDal.GetListByFilter(filter);
        }

        public void TInsert(Genre entity)
        {
            //var validationResult = _validator.Validate(entity);
            //if (!validationResult.IsValid)
            //{
            //    throw new ValidationException(validationResult.Errors);

            //}
            _validator.ValidateAndThrow(entity);

            _genreDal.Insert(entity);
        }

        public void TUpdate(Genre entity)
        {
            _genreDal.Update(entity);
        }


    }
}
