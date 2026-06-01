using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
namespace Internal_IT_Helpdesk_Lite.Areas.Admin.Controllers

{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();

            return View(roles);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleVM vm)
        {
            if (ModelState.IsValid)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = vm.RoleName
                };

                await _roleManager.CreateAsync(role);

                return RedirectToAction("Index");
            }

            return View(vm);
        }
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role != null)
            {
                await _roleManager.DeleteAsync(role);
            }

            return RedirectToAction("Index");
        }
    }
}