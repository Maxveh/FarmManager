using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Services;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context, IOrderService orderService)
        {
            _orderService = orderService;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = await _orderService.GetOrdersByUserAsync(userId);
            return View(orders);
        }

        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderAsync(id);
            return View(order);
        }

        [Authorize(Roles = SD.Role_FarmManager)]
        public async Task<IActionResult> ManageOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus status)
        {
            try
            {
                await _orderService.UpdateOrderStatusAsync(orderId, status);
                TempData["SuccessMessage"] = "Order status updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to update order status: " + ex.Message;
            }
            return RedirectToAction(nameof(Track));
        }

        [Authorize]
        public IActionResult Track()
        {
            var orders = _context.Orders
                .Include(o => o.Items)
                .ThenInclude(oi => oi.StockItem)
                //.Where(o => o.Status == OrderStatus.Delivered)
                .ToList();

           

            return View(orders); // Return the list of orders
        }

    }
}
