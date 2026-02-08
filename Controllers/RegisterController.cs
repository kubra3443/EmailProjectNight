using EmailNightProject.Dtos;
using EmailNightProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EmailNightProject.Controllers
{
	public class RegisterController : Controller
	{
		private readonly UserManager<AppUser> _userManager;

		public RegisterController(UserManager<AppUser> userManager)
		{
			_userManager = userManager;
		}

		[HttpGet]
		public IActionResult CreateUser()
		{
			return View();
		}


		[HttpPost]
		public async Task<IActionResult> CreateUser(UserRegisterDto userRegisterDto)
		{
            Random rnd = new Random();
            int x = rnd.Next(100000, 1000000);
            AppUser appUser=new AppUser()
			{
				UserName = userRegisterDto.Username,
				Email = userRegisterDto.Email,
				Name = userRegisterDto.Name,
				Surname = userRegisterDto.Surname,
				ConfirmCode=x.ToString()
			};
            var result = await _userManager.CreateAsync(appUser, userRegisterDto.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("UserLogin", "Login");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View();
        }
	}
}
