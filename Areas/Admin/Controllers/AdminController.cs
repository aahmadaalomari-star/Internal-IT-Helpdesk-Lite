using Internal_IT_Helpdesk_Lite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internal_IT_Helpdesk_Lite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalTickets =
                _context.Tickets.Count();

            ViewBag.PendingTickets =
                _context.Tickets.Count(
                    t => t.Status == "Pending");

            ViewBag.ResolvedTickets =
                _context.Tickets.Count(
                    t => t.Status == "Resolved");

            ViewBag.HighPriorityTickets =
                _context.Tickets.Count(
                    t => t.Priority == "High");

            return View();
        }

        public async Task<IActionResult> Tickets(
            string search,
            string status,
            string priority)
        {
            var tickets = _context.Tickets
                .Include(t => t.User)
                .Include(t => t.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                tickets = tickets.Where(t =>
                    t.Title.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                tickets = tickets.Where(t =>
                    t.Status == status);
            }

            if (!string.IsNullOrEmpty(priority))
            {
                tickets = tickets.Where(t =>
                    t.Priority == priority);
            }

            return View(await tickets.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.User)
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Ticket ticket)
        {
            var existingTicket =
                await _context.Tickets.FindAsync(ticket.Id);

            if (existingTicket == null)
            {
                return NotFound();
            }

            existingTicket.Status =
                ticket.Status;

            existingTicket.TechnicianNotes =
                ticket.TechnicianNotes;

            await _context.SaveChangesAsync();

            return RedirectToAction("Tickets");
        }
    }
}