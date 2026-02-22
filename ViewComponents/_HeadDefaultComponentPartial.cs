using Microsoft.AspNetCore.Mvc;

namespace EmailNightProject.ViewComponents
{
    public class _HeadDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
