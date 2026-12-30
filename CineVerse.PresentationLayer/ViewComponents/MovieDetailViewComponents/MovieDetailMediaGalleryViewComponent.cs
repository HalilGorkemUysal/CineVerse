using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieDetailViewComponents
{
    public class MovieDetailMediaGalleryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(Movie movie)
        {
            return View(movie);
        }
    }
}
