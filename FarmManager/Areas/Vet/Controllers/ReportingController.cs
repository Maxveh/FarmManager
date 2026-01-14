using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.Vet.Controllers
{
    public class ReportingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = SD.Role_Vet)]
        public async Task<IActionResult> VaccinationReport(DateTime? startDate, DateTime? endDate)
        {
            startDate ??= DateTime.Today.AddMonths(-1);
            endDate ??= DateTime.Today;

            var report = await _context.VaccinationRecords
                .Where(r => r.VetVisitRecord.Booking.VetBookingSlot.StartTime >= startDate &&
                            r.VetVisitRecord.Booking.VetBookingSlot.StartTime <= endDate)
                .GroupBy(r => r.VaccineType)
                .Select(g => new VaccinationReportViewModel
                {
                    VaccineName = g.Key.Name,
                    TotalAnimalsVaccinated = g.Sum(r => r.AnimalCount),
                    TotalRevenue = g.Sum(r => r.AnimalCount * r.VaccineType.Cost)
                })
                .ToListAsync();

            return View(report);
        }
    }

}
