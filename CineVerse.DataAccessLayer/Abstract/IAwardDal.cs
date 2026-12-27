using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IAwardDal : IGenericDal<Award>
    {
        Award GetAwardsWithMovieAndActorAndDirectorById(int id);
        bool AwardNameExists(string name, int excludedId = 0);
    }
}
