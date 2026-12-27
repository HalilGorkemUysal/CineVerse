using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Concrete
{
    public class DirectorManager : IDirectorService
    {
        private readonly IDirectorDal _dal;
        public DirectorManager(IDirectorDal dal)
        {
            _dal = dal;
        }

        public List<Director> TGetDirectorsWithMoviesAndAwards()
        {
            return _dal.GetDirectorsWithMoviesAndAwards();
        }

        public Director? GetDirectorWithMoviesAndAwardsById(int id)
        {
            return _dal.GetDirectorWithMoviesAndAwardsById(id);
        }

    }
}
