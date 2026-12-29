using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.MovieViewComponents
{
    public class MovieStyleViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
