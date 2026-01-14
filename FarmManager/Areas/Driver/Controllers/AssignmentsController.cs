using FarmManager.Data;
using FarmManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.Driver.Controllers
{
    [Area("Driver")]

    public class AssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
       


        public AssignmentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
     
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult OrderAccepted()
        {
            return View();
        }

        public IActionResult create()
        {
            return View();
        }

        public IActionResult DriverAssignments()
        {
            var currentAdminId = _userManager.GetUserId(User); // Get the ID of the logged-in university
            var pendingApplications = _context.DriverAssigns
            .Where(a => a.Status == DriverStatus.Pending)
            .Include(a => a.Order);
            //.Include(a => a.Admin);

            return View(pendingApplications);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveDriverAssignments(int id)
        {
            var application = await _context.DriverAssigns
                .Include(a => a.Order)
                .FirstOrDefaultAsync(a => a.DriverAssignId == id);

            if (application == null)
            {
                return NotFound();
            }

            application.Status = DriverStatus.Approved;
            _context.DriverAssigns.Update(application);
            await _context.SaveChangesAsync();




            return RedirectToAction("OrderAccepted");
        }

    }
}
