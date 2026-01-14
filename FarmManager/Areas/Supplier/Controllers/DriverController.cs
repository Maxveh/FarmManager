using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.Supplier.Controllers
{
    [Area("Supplier")]
    public class DriverController : Controller
    {

        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;


        public DriverController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }



        public IActionResult Create()
        {
            return View();
        }

        public IActionResult DriverRedirect()
        {
            return View();
        }




        public IActionResult Assign()
        {
            var currentUserId = _userManager.GetUserId(User);
            var allUsers = _userManager.Users.ToList();
            var inspectorUsers = allUsers.Where(u => _userManager.IsInRoleAsync(u, SD.Role_Driver).Result).ToList();

            ViewBag.Inspector = inspectorUsers;

            var orders = _db.Orders
                .Where(o => o.Status == OrderStatus.Processing)
                .ToList();
            ViewBag.Orders = orders;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Assign(int orderId, string inspectorId)
        {
            var order = await _db.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            var inspector = await _userManager.FindByIdAsync(inspectorId);

            if (order == null || inspector == null)
            {
                return NotFound();
            }

            var assignmentDetails = new DriverAssignConfirmationViewModel
            {
                OrderId = orderId,
                InspectorId = inspectorId,
                OrderDetails = order,
                InspectorDetails = inspector
            };

            return View("ConfirmAssignment", assignmentDetails);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmAssignment(DriverAssignConfirmationViewModel model)
        {
            var order = await _db.Orders.FindAsync(model.OrderId);

            var application = new DriverAssign
            {
                OrderId = model.OrderId,
                Order = order,
                InspectorId = model.InspectorId,
                Status = DriverStatus.Pending,
                SubmittedOn = DateTime.Now
            };

            _db.DriverAssigns.Add(application);
            await _db.SaveChangesAsync();

            return RedirectToAction("DriverRedirect");
        }



        
    }
}
