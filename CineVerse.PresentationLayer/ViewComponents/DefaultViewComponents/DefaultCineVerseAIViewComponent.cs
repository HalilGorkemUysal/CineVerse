using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents.DefaultViewComponents
{
    public class DefaultCineVerseAIViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
