using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internal_IT_Helpdesk_Lite.Controllers
{
    [Authorize(Roles = "Employee")]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var tickets = await _context.Tickets
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return View(tickets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                ticket.UserId = _userManager.GetUserId(User);

                ticket.Status = "Pending";

                ticket.CreatedAt = DateTime.Now;

                _context.Tickets.Add(ticket);

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();

            return View(ticket);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            var ticket = await _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.User)
                .FirstOrDefaultAsync(
                    t => t.Id == id &&
                    t.UserId == userId);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }
    }
}