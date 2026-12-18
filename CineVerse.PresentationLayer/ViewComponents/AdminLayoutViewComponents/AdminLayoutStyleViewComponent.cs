using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.AdminLayoutViewComponents
{
    public class AdminLayoutStyleViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
