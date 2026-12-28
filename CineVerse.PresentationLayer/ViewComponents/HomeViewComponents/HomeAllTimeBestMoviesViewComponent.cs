using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.HomeViewComponents
{
    public class HomeAllTimeBestMoviesViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
