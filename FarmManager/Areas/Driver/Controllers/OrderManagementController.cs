using FarmManager.Areas.FarmManager.Controllers;
using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FarmManager.Areas.Driver.Controllers
{
    [Area("Driver")]

    public class OrderManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<OrderController> _logger;
        private readonly IMessageService _messageService;
        public OrderManagementController(ApplicationDbContext context, UserManager<IdentityUser> userManager, ILogger<OrderController> logger, IMessageService messageService)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _messageService = messageService;
        }

        public async Task<IActionResult> Index()
        {


            var orders = await _context.Orders
            .Where(o => o.Status == OrderStatus.Processing)
           .Include(o => o.User)
           .OrderByDescending(o => o.OrderDate)
           .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus newStatus)
        {
            // Fetch the order with the specified orderId, including related User and OrderItems
            var order = await _context.Orders
                .Include(o => o.User) // Eager loading the User
                .Include(o => o.Items) // Eager loading the OrderItems
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            // Update the order status
            order.Status = newStatus;
            await _context.SaveChangesAsync();

            // Generate a confirmation PIN
            var confirmationPin = new Random().Next(1000, 9999).ToString();

            // Fetch all users in memory
            var users = await _userManager.Users.OfType<ApplicationUser>().ToListAsync();

            ApplicationUser landlordUser = null;

            // Iterate over users to find the first one in the "Landlord" role
            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, SD.Role_FarmManager))
                {
                    landlordUser = user;
                    break;
                }
            }

            // If a landlord user is found, send messages to both the landlord and the sender
            if (landlordUser != null)
            {
                // Prepare the message content for the landlord
                var subjectLandlord = $"Order #{order.Id} Status Update";
                var contentLandlord = $"Dear Farm manager,\n\n" +
                                      $"The status of the order #{order.Id} has been updated to {newStatus}.\n\n" +
                                      $"Order Details:\n" +
                                      $"Total Amount: {order.TotalAmount:C}\n" +
                                      $"Order Date: {order.OrderDate}\n" +
                                      $"Delivery Address: {order.ShippingAddress}\n\n" +
                                      $"Please use the following PIN to confirm the delivery with the delivery person: {confirmationPin}\n\n" +
                                      $"Thank you for shopping with us!\n\n" +
                                      $"Best regards,\nYour Company Name";

                // Send the message to the landlord
                await _messageService.SendMessage(
                    User.FindFirstValue(ClaimTypes.NameIdentifier), // senderId
                    landlordUser.Id, // receiverId
                    subjectLandlord, // subject
                    contentLandlord, // content
                    new Dictionary<string, string>
                    {
                { "OrderId", order.Id.ToString() },
                { "ConfirmationPin", confirmationPin }
                    } // metadata
                );

                // Prepare the message content for the sender
                var subjectSender = $"PIN Sent for Order #{order.Id}";
                var contentSender = $"Dear {order.User.UserName},\n\n" +
                                    $"A PIN [{confirmationPin}] has been sent to the landlord you're about to deliver the package to.\n\n" +
                                    $"Please use this PIN to confirm their identity when delivering the package.\n\n" +
                                    $"Best regards,\nYour Company Name";

                // Send the message to the sender
                await _messageService.SendMessage(
                    User.FindFirstValue(ClaimTypes.NameIdentifier), // senderId
                    User.FindFirstValue(ClaimTypes.NameIdentifier), // receiverId (same as sender)
                    subjectSender, // subject
                    contentSender, // content
                    new Dictionary<string, string>
                    {
                { "OrderId", order.Id.ToString() },
                { "ConfirmationPin", confirmationPin }
                    } // metadata
                );
            }

            _logger.LogInformation($"Order {orderId} status updated to {newStatus} by user {User.Identity.Name}");

            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> AcceptedAssignments()
        {
            var acceptedAssignments = await _context.DriverAssigns
                .Where(da => da.Order.Status != OrderStatus.Delivered && da.Status == DriverStatus.Approved)
                .Include(da => da.Order)
                .ThenInclude(o => o.User)
                .ToListAsync();

            return View(acceptedAssignments);
        }
        public async Task<IActionResult> GetSignature(int id)
        {
            var assignment = await _context.DriverAssigns
                .Include(da => da.Order)
                .ThenInclude(o => o.Items)
                .Include(da => da.Order.User)
                .FirstOrDefaultAsync(da => da.DriverAssignId == id);

            if (assignment == null)
            {
                return NotFound();
            }

            // Pass the confirmation PIN to the view
            ViewBag.ConfirmationPin = assignment.Order.ConfirmationPin;

            return View(assignment);
        }


        [HttpPost]
        public async Task<IActionResult> SaveSignature(int id, string signatureData)
        {
            var assignment = await _context.DriverAssigns
                .Include(da => da.Order)
                .FirstOrDefaultAsync(da => da.DriverAssignId == id);

            if (assignment == null)
            {
                return NotFound();
            }

            var signature = new Signature
            {
                DriverAssignId = assignment.DriverAssignId,
                OrderId = assignment.OrderId,
                SignatureData = signatureData,
                CreatedAt = DateTime.UtcNow
            };

            _context.Signatures.Add(signature);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewSignature), new { id = signature.Id });
        }


        public async Task<IActionResult> ViewSignature(int id)
        {
            var signature = await _context.Signatures
                .Include(s => s.DriverAssign)
                .Include(s => s.Order)
                .ThenInclude(o => o.Items)
                .Include(s => s.Order.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (signature == null)
            {
                return NotFound();
            }

            return View(signature);
        }
        [HttpPost]
        public async Task<IActionResult> SendToAdmin(int id)
        {
            var signature = await _context.Signatures
                .Include(s => s.DriverAssign)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (signature == null)
            {
                return NotFound();
            }

            signature.SentToAdmin = true;
            signature.SentToAdminAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SendToAdminRedirect));
        }

        public async Task<IActionResult> AdminConfirmation()
        {
            var signatures = await _context.Signatures
                .Include(s => s.DriverAssign)
                .Include(s => s.Order)
                .ThenInclude(o => o.Items)
                .Include(s => s.Order.User)
                .Where(s => s.SentToAdmin && !s.AdminConfirmed)
                .ToListAsync();

            return View(signatures);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmSignature(int id)
        {
            var signature = await _context.Signatures.FindAsync(id);

            if (signature == null)
            {
                return NotFound();
            }

            signature.AdminConfirmed = true;
            signature.AdminConfirmedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // You might want to update the order status here as well
            var order = await _context.Orders.FindAsync(signature.OrderId);
            if (order != null)
            {
                order.Status = OrderStatus.Delivered; // Assuming you have this status
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(ConfirmSignRedirect));
        }

        public IActionResult SendToAdminRedirect()
        {

            return View();
        }

        public IActionResult ConfirmSignRedirect()
        {

            return View();
        }
    }
}
