using FarmManager.Data;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]
    public class FarmManagerBookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FarmManagerBookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            var bookings = await _context.Bookings
                .Include(b => b.VetBookingSlot)
                .Include(b => b.Services)
                    .ThenInclude(s => s.VaccineType)
                .Include(b => b.Services)
                    .ThenInclude(s => s.CheckupType)
                .Where(b => b.FarmManagerId == currentUser.Id && b.Status == Models.BookingStatus.Confirmed)
                .OrderByDescending(b => b.VetBookingSlot.StartTime)
                .ToListAsync();

            return View(bookings);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.VetBookingSlot)
                .Include(b => b.Services)
                    .ThenInclude(s => s.VaccineType)
                .Include(b => b.Services)
                    .ThenInclude(s => s.CheckupType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
    }
}
