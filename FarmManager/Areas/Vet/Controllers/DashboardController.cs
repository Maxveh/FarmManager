using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.Vet.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = SD.Role_Vet + "," + SD.Role_FarmManager)]
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var isVet = await _userManager.IsInRoleAsync(currentUser, SD.Role_Vet);

            var upcomingAppointments = _context.Bookings
                .Where(b => b.Status == BookingStatus.Confirmed);
            var completedVisits = _context.VetVisitRecords
                .Where(v => v.IsCompleted);

            if (!isVet)
            {
                upcomingAppointments = upcomingAppointments.Where(b => b.FarmManagerId == currentUser.Id);
                completedVisits = completedVisits.Where(v => v.Booking.FarmManagerId == currentUser.Id);
            }

            var viewModel = new DashboardViewModel
            {
                UpcomingAppointmentsCount = await upcomingAppointments.CountAsync(),
                CompletedVisitsCount = await completedVisits.CountAsync(),
                TotalRevenue = await _context.Bookings
                    .Where(b => b.IsPaid)
                    .SumAsync(b => b.TotalCost),
                RecentBookings = await _context.Bookings
                    .Include(b => b.VetBookingSlot)
                    .Include(b => b.FarmManager)
                    .OrderByDescending(b => b.VetBookingSlot.StartTime)
                    .Take(10)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}
