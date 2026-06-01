using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Internal_IT_Helpdesk_Lite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index(string search)
        {
            var users = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u =>
                    u.FullName.Contains(search));
            }

            return View(users.ToList());
        }

        public async Task<IActionResult> MakeAdmin(string id)
        {
            var user =
                await _userManager.FindByIdAsync(id);

            if (user != null)
            {
                if (!await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    await _userManager.RemoveFromRoleAsync(
                        user,
                        "Employee");

                    await _userManager.AddToRoleAsync(
                        user,
                        "Admin");
                }
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MakeEmployee(string id)
        {
            var user =
                await _userManager.FindByIdAsync(id);

            if (user != null)
            {
                if (!await _userManager.IsInRoleAsync(user, "Employee"))
                {
                    await _userManager.RemoveFromRoleAsync(
                        user,
                        "Admin");

                    await _userManager.AddToRoleAsync(
                        user,
                        "Employee");
                }
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Block(string id)
        {
            var user =
                await _userManager.FindByIdAsync(id);

            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index");
                }

                user.LockoutEnd =
                    DateTime.Now.AddYears(100);

                await _userManager.UpdateAsync(user);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Unblock(string id)
        {
            var user =
                await _userManager.FindByIdAsync(id);

            if (user != null)
            {
                user.LockoutEnd = null;

                await _userManager.UpdateAsync(user);
            }

            return RedirectToAction("Index");
        }
    }
}