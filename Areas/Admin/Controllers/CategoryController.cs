using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Internal_IT_Helpdesk_Lite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categories =
                _context.Categories.ToList();

            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                name = name.Trim();

                name =
                    char.ToUpper(name[0]) +
                    name.Substring(1).ToLower();

                bool exists = _context.Categories
                    .Any(c =>
                        c.Name.ToLower() == name.ToLower());

                if (!exists)
                {
                    Category category = new Category
                    {
                        Name = name
                    };

                    _context.Categories.Add(category);

                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}