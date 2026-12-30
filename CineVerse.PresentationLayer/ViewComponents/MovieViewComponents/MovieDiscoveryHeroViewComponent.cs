using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieDiscoveryHeroViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
