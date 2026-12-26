using CineVerse.BusinessLayer.Abstract;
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
    public class AwardManager : IAwardService
    {
        private readonly IAwardDal _dal;
        public AwardManager(IAwardDal dal)
        {
            _dal = dal;
        }
        public void TDelete(Award entity)
        {
            _dal.Delete(entity);
        }

        public List<Award> TGetAll()
        {
            return _dal.GetAll();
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
            _dal.Insert(entity);
        }

        public void TUpdate(Award entity)
        {
            _dal.Update(entity);
        }
    }
}
