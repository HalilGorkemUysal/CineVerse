using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IDirectorDal : IGenericDal<Director>
    {
        List<Director> GetDirectorsWithMoviesAndAwards();
        Director? GetDirectorWithMoviesAndAwardsById(int id);
    }
}
