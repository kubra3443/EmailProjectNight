using Microsoft.AspNetCore.Mvc;

namespace EmailNightProject.ViewComponents
{
    public class _ThemeSettingDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
