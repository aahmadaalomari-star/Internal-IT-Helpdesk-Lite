using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Internal_IT_Helpdesk_Lite.Controllers
{
    public class RedirectController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RedirectController(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var user =
                await _userManager.GetUserAsync(User);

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
    }
}