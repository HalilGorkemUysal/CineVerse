using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.DefaultViewComponents
{
    public class DefaultHeroSlider : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
