using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IGenreService : IGenericService<Genre>
    {
        void TDeactivateGenreStatus(int id);
        void TActivateGenreStatus(int id);
    }
}
