using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.DefaultViewComponents
{
    public class DefaultTrendingMovies : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
