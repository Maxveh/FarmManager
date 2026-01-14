using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Services;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FarmManager.Areas.Vet.Controllers
{
    [Area("Vet")]

    public class VetBookingController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IBookingService _bookingService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VetBookingController> _logger;

        public VetBookingController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IBookingService bookingService, ILogger<VetBookingController> logger)
        {
            _userManager = userManager;
            _bookingService = bookingService;
            _context = context;
            _logger = logger;
            _logger = logger;
        }

        [Authorize(Roles = SD.Role_Vet)]
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var bookingSlots = await _context.VetBookingSlots
                .Where(v => v.VetId == currentUser.Id)
                .OrderByDescending(v => v.StartTime)
                .ToListAsync();

            return View(bookingSlots);
        }

        [Authorize(Roles = SD.Role_Vet)]
        public IActionResult CreateBookingSlot()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_Vet)]
        public async Task<IActionResult> CreateBookingSlot(VetBookingSlot model)
        {
            //if (ModelState.IsValid)
            //{
                var currentUser = await _userManager.GetUserAsync(User);
                model.VetId = currentUser.Id;
                _context.VetBookingSlots.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            //}
            //return View(model);
        }

        public async Task<IActionResult> BookAppointment()
        {
            var startDate = DateTime.Today;
            var endDate = startDate.AddMonths(1);
            var availableSlots = await _bookingService.GetAvailableSlots(startDate, endDate);
            ViewBag.VaccineTypes = await _context.VaccineTypes.ToListAsync();
            ViewBag.CheckupTypes = await _context.CheckupTypes.ToListAsync();
            return View(availableSlots);
        }

        //[HttpPost]
        //[Authorize(Roles = SD.Role_FarmManager)]
        //public async Task<IActionResult> BookAppointment(int slotId, List<BookingService> services)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    try
        //    {
        //        var booking = await _bookingService.CreateBooking(slotId, currentUser.Id, services);
        //        return RedirectToAction("PaymentConfirmation", new { id = booking.Id });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        ModelState.AddModelError("", ex.Message);
        //        return RedirectToAction("BookAppointment");
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> BookAppointment(int slotId, List<BookingService> services)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            try
            {
                // Filter out services with no animals selected
                services = services.Where(s => s.AnimalCount > 0).ToList();

                var booking = await _bookingService.CreateBooking(slotId, currentUser.Id, services);

                // Ensure services are loaded
                await _context.Entry(booking)
                    .Collection(b => b.Services)
                    .LoadAsync();

                // Calculate total cost
                decimal totalCost = booking.Services.Sum(s =>
                    (s.VaccineType?.Cost ?? s.CheckupType.Cost) * s.AnimalCount);

                booking.TotalCost = totalCost;
                await _context.SaveChangesAsync();

                return RedirectToAction("PaymentConfirmation", new { id = booking.Id });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("BookAppointment");
            }
        }

        [Authorize(Roles = SD.Role_FarmManager)]
        //public async Task<IActionResult> PaymentConfirmation(int id)
        //{
        //    var booking = await _context.Bookings
        //        .Include(b => b.VetBookingSlot)
        //        .Include(b => b.Services)
        //        .ThenInclude(s => s.VaccineType)
        //        .Include(b => b.Services)
        //        .ThenInclude(s => s.CheckupType)
        //        .FirstOrDefaultAsync(b => b.Id == id);

        //    if (booking == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(booking);
        //}
        public async Task<IActionResult> PaymentConfirmation(int id)
        {
            try
            {
                var booking = await _context.Bookings
                    .Include(b => b.VetBookingSlot)
                    .Include(b => b.Services)
                        .ThenInclude(s => s.VaccineType)
                    .Include(b => b.Services)
                        .ThenInclude(s => s.CheckupType)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (booking == null)
                {
                    _logger.LogWarning($"Booking with ID {id} not found.");
                    return NotFound($"Booking with ID {id} not found.");
                }

                if (booking.Services == null || !booking.Services.Any())
                {
                    _logger.LogWarning($"No services found for booking with ID {id}.");
                }

                // Recalculate total cost to ensure it's correct
                booking.TotalCost = booking.Services?.Sum(s =>
                    (s.VaccineType?.Cost ?? s.CheckupType?.Cost ?? 0) * s.AnimalCount) ?? 0;

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while processing payment confirmation for booking ID {id}.");
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_FarmManager)]
        public async Task<IActionResult> ConfirmPayment(int bookingId)
        {
            try
            {
                await _bookingService.ConfirmPayment(bookingId);
                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("PaymentConfirmation", new { id = bookingId });
            }
        }

        [Authorize(Roles = SD.Role_Vet)]
        public async Task<IActionResult> RecordVisit(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Services)
                .ThenInclude(s => s.VaccineType)
                .Include(b => b.Services)
                .ThenInclude(s => s.CheckupType)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
            {
                return NotFound();
            }

            var record = new VetVisitRecord { BookingId = bookingId };
            ViewBag.Booking = booking;
            return View(record);
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_Vet)]
        public async Task<IActionResult> RecordVisit(VetVisitRecord record)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _bookingService.RecordVisit(record.BookingId, record);
                    return RedirectToAction("Index");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(record);
        }

        public async Task<IActionResult> ConfirmBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.VetBookingSlot)
                .Include(b => b.Services)
                    .ThenInclude(s => s.VaccineType)
                .Include(b => b.Services)
                    .ThenInclude(s => s.CheckupType)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(int id, bool confirmed)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            if (confirmed)
            {
                booking.IsPaid = true;
                booking.ConfirmationDate = DateTime.Now;
                booking.Status = BookingStatus.Confirmed;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(ConfirmBooking), new { id });
        }
    }

}
