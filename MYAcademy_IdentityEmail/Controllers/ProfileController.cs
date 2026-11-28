using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public ProfileController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public ProfileController(Microsoft.AspNetCore.Identity.UserManager userManager)
        {
            _userManager = userManager;
        }




        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            

            var model = new ProfileViewModel
            {
               Name=user.Name,
               Username = user.UserName
               Email = user.Email
               ImageUrl = user.ImageUrl
            }

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Index(ProfileViewModel profileViewModel)
        {
            var user =await  _userManager.GetUserAsync(User);
            user.Name = profileViewModel.Name;
            user.Surname = profileViewModel.Surname;
            _userManager.UpdateAsync(user);
            return RedirectToAction("Index")

            


        }





    }
}
