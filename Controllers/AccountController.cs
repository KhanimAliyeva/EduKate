using EduKate.Models;
using EduKate.ViewModels.UserVM;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EduKate.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAsync(LoginVM vm)
        {
            if (ModelState.IsValid)
            {
                return View(vm);
            }
            var user = _userManager.FindByEmailAsync(vm.Email);
            if (user == null)
            {
                ModelState.AddModelError("Email", "Email or pass is wrong");
                return View(vm);
            }

            var signInUser = _signInManager.PasswordSignInAsync(await user, vm.Password, false, true);
            if (signInUser == null)
            {
                ModelState.AddModelError("Password", "Email or pass is wrong");
                return View(vm);
            }


            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            AppUser user = new()
            {
                UserName = vm.Username,
                Fullname=vm.Fullname,
                Email=vm.Email,
                
            };

            var result =await  _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Member");
            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("Index", "Home");

            return View();
        }

        public async Task<IActionResult> LogoutAsync()
        {
           await _signInManager.SignOutAsync();
            return View();
        }

        public async Task<IActionResult> CreateRolesAsync()
        {
           await _roleManager.CreateAsync(new() { Name = "Admin" });
           await _roleManager.CreateAsync(new() { Name = "Member" });
            return Ok("Roles Created");
        }
    }
}
