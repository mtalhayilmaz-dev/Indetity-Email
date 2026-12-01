using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _emailContext;

        private readonly IWebHostEnvironment _webHostEnvironment;


        public ProfileController(UserManager<AppUser> userManager, EmailContext emailContext, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _emailContext = emailContext;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            return View(user);
        }


        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var value = await _userManager.GetUserAsync(User);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(AppUser a)
        {
            var user = await _userManager.GetUserAsync(User);
            user.Name = a.Name;
            user.Surname = a.Surname;
            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> UpdateProfileImage(IFormFile ImageFile)
        {
            var user = await _userManager.GetUserAsync(User);

            if (ImageFile != null)
            {
                var extension = Path.GetExtension(ImageFile.FileName);

                var newImageName = Guid.NewGuid() + extension;

                var location = Path.Combine(_webHostEnvironment.WebRootPath, "userImages", newImageName);

                var stream = new FileStream(location, FileMode.Create);

                await ImageFile.CopyToAsync(stream);

                stream.Close();

                user.ImageUrl = "/userImages/" + newImageName;

                await _userManager.UpdateAsync(user);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (newPassword != confirmPassword)
            {
                ViewBag.Eror = "Yeni şifreler birbiriyle eşleşmiyor";
                return View(user);
            }

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Eror = string.Join(" ", result.Errors.Select(e => e.Description));
            return View(user);
        }








    }
}
