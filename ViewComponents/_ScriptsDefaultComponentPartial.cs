using Microsoft.AspNetCore.Mvc;

namespace EmailNightProject.ViewComponents
{
    public class _ScriptsDefaultComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
