using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.DefaultViewComponents
{
    public class DefaultTopTenThisWeekMoviesViewComponent : ViewComponent
    {  
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
