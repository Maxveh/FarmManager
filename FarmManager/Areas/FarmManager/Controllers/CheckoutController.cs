using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class CheckoutController : Controller
    {
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IOrderService _orderService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SandboxPaymentGateway _paymentGateway;


        public CheckoutController(SandboxPaymentGateway paymentGateway, IShoppingCartService shoppingCartService, IOrderService orderService, ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _shoppingCartService = shoppingCartService;
            _orderService = orderService;
            _context = context;
            _userManager = userManager;
            _paymentGateway = paymentGateway;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _shoppingCartService.GetCartAsync(userId);
            return View(cart);
        }

        //[Authorize]
        //[HttpPost]
        //public async Task<IActionResult> PlaceOrder(Order order)
        //{

        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        order.UserId = userId;
        //        await _orderService.CreateOrderAsync(order);
        //        await _shoppingCartService.ClearCartAsync(userId);
        //        return RedirectToAction(nameof(OrderConfirmation), new { orderId = order.Id });
        //}

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(Order order)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(order);
            //}

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                order.UserId = userId;
                var orderId = await _orderService.CreateOrderAsync(order);

                if (orderId > 0)
                {
                    return RedirectToAction(nameof(OrderConfirmation), new { orderId = orderId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create order. Please try again.");
                    var cart = await _shoppingCartService.GetCartAsync(userId);
                    return View("Index", cart);
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                ModelState.AddModelError("", "An error occurred while processing your order. Please try again later.");
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var cart = await _shoppingCartService.GetCartAsync(userId);
                return View("Index", cart);
            }
        }



        [Authorize]
        public async Task<IActionResult> OrderConfirmation(int orderId)
        {
            // Fetch the order by ID from the order service
            var order = await _orderService.GetOrderAsync(orderId);

            // If the order is not found, return a 404 or handle it accordingly
            if (order == null)
            {
                return NotFound();
            }

            // Return the view with the order object
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> InitiatePayment(int orderId, string paymentMethod, string cardNumber, string expiryDate, string cvv)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            var (success, transactionId) = await _paymentGateway.InitiatePayment(order.TotalAmount, paymentMethod, cardNumber, expiryDate, cvv);

            if (success)
            {
                order.Status = OrderStatus.Pending;
                order.TransactionId = transactionId;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(PaymentPending), new { orderId = order.Id });
            }
            else
            {
                ModelState.AddModelError("", "Payment initiation failed. Please check your card details and try again.");
                return View("Confirmation", order);
            }
        }

        public async Task<IActionResult> PaymentPending(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> AdminDashboard()
        {
            var pendingPaymentOrders = await _context.Orders
                .Where(o => o.Status == OrderStatus.Pending)
                .ToListAsync();

            return View(pendingPaymentOrders);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> ConfirmPayment(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            var paymentConfirmed = await _paymentGateway.ConfirmPayment(order.TransactionId);

            if (paymentConfirmed)
            {
                order.Status = OrderStatus.Processing;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(AdminDashboard));
            }
            else
            {
                ModelState.AddModelError("", "Payment confirmation failed. Please try again.");
                return View("AdminDashboard", order);
            }
        }

    }
}
