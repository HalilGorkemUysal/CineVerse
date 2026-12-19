using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IGenreDal : IGenericDal<Genre>
    {
        void DeactivateGenreStatus(int id);
        void ActivateGenreStatus(int id);
    }
}
