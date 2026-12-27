using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IAwardService : IGenericService<Award>
    {
        Award TGetAwardsWithMovieAndActorAndDirectorById(int id);
        bool TAwardNameExists(string name);
    }
}
