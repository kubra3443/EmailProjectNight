using Microsoft.AspNetCore.Mvc;

namespace EmailNightProject.ViewComponents
{
    public class _NavbarDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
