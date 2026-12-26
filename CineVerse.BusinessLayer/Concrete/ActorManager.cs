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
    public class ActorManager : IActorService
    {
        private readonly IActorDal _actorDal;
        public ActorManager(IActorDal actorDal)
        {
            _actorDal = actorDal;
        }
        public void TDelete(Actor entity)
        {
            if (entity != null)
            {
                _actorDal.Delete(entity);
            }
            else
            {
                //Uyarı mesajı
            }
        }

        public List<Actor> TGetActorsWithMovies()
        {
            return _actorDal.GetActorsWithMovies();
        }

        public Actor TGetActorWithMoviesById(int id)
        {
            return _actorDal.GetActorWithMoviesById(id);
        }

        public List<Actor> TGetAll()
        {
            return _actorDal.GetAll();
        }

        public Actor TGetById(int id)
        {
            return _actorDal.GetById(id);
        }

        public List<Actor> TGetListByFilter(Expression<Func<Actor, bool>> filter)
        {
            return _actorDal.GetListByFilter(filter);
        }

        public void TInsert(Actor entity)
        {
            if (entity.ActorName != null && entity.ActorName.Length > 5 &&
                entity.ActorBirthPlace != null && entity.ActorNationality != null)
            {

            }
            else
            {
                //Hata mesajı
            }
        }

        public void TUpdate(Actor entity)
        {
            if (entity == null)
            {
                // Oyuncu bilgileri boş olamaz.
            }
            else if (entity.ActorId <= 0)
            {
                // Geçersiz oyuncu ID değeri.
            }
            else if (_actorDal.GetById(entity.ActorId) == null)
            {
                // Güncellenecek oyuncu bulunamadı.
            }
            else if (string.IsNullOrWhiteSpace(entity.ActorName))
            {
                // Oyuncu adı boş olamaz.
            }
            else if (entity.ActorName.Length < 2 ||
                     entity.ActorName.Length > 50)
            {
                // Oyuncu adı 2-50 karakter arasında olmalıdır.
            }
            else if (string.IsNullOrWhiteSpace(entity.ActorSurname))
            {
                // Oyuncu soyadı boş olamaz.
            }
            else if (entity.ActorSurname.Length > 50)
            {
                // Oyuncu soyadı 50 karakteri geçemez.
            }
            else if (entity.ActorBirthDate > DateTime.Today)
            {
                // Doğum tarihi gelecekte olamaz.
            }
            else if (string.IsNullOrWhiteSpace(entity.ActorBirthPlace))
            {
                // Doğum yeri boş olamaz.
            }
            else if (string.IsNullOrWhiteSpace(entity.ActorNationality))
            {
                // Uyruk bilgisi boş olamaz.
            }
            else if (entity.ActorBiography != null &&
                     entity.ActorBiography.Length > 2000)
            {
                // Biyografi 2000 karakteri geçemez.
            }
            else if (!string.IsNullOrWhiteSpace(entity.ActorImageUrl) &&
                     (!Uri.TryCreate(entity.ActorImageUrl,
                         UriKind.Absolute, out var uri) ||
                      (uri.Scheme != Uri.UriSchemeHttp &&
                       uri.Scheme != Uri.UriSchemeHttps)))
            {
                // Geçersiz görsel adresi.
            }
            else
            {
                _actorDal.Update(entity);
            }
        }
    }
}
