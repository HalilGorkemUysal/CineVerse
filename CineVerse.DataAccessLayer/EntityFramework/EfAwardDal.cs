using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfAwardDal : GenericRepository<Award>, IAwardDal
    {
        public EfAwardDal(CineverseContext context) : base(context)
        {
            
        }



    }
}
