using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Internal_IT_Helpdesk_Lite.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    FullName = vm.FullName,
                    Email = vm.Email,
                    UserName = vm.Email
                };

                var result = await _userManager.CreateAsync(
                    user,
                    vm.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(
                        user,
                        "Employee");

                    await _signInManager.SignInAsync(
                        user,
                        false);

                    return RedirectToAction(
                        "Index",
                        "Ticket");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description);
                }
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (ModelState.IsValid)
            {
                var user =
                    await _userManager.FindByEmailAsync(vm.Email);

                if (user != null &&
                    user.LockoutEnd != null &&
                    user.LockoutEnd > DateTime.Now)
                {
                    TempData["Blocked"] =
                        "Your account has been blocked.";

                    return View(vm);
                }

                var result =
                    await _signInManager.PasswordSignInAsync(
                        vm.Email,
                        vm.Password,
                        false,
                        false);

                if (result.Succeeded)
                {
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction(
                            "Index",
                            "Admin",
                            new { area = "Admin" });
                    }

                    return RedirectToAction(
                        "Index",
                        "Ticket");
                }

                ModelState.AddModelError(
                    "",
                    "Invalid Login Attempt");
            }

            return View(vm);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(
                "Login");
        }
    }
}