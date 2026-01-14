using FarmManager.Models;
using FarmManager.Services;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FarmManager.Areas.Supplier.Controllers
{
    [Area("Supplier")]

    public class SupplierController : Controller
    {
        private readonly IStockItemService _stockItemService;
        private readonly UserManager<IdentityUser> _userManager;

        public SupplierController(IStockItemService stockItemService, UserManager<IdentityUser> userManager)
        {
            _stockItemService = stockItemService;
            _userManager = userManager;
        }

        [Authorize(Roles = SD.Role_Supplier)]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var stockItems = await _stockItemService.GetStockItemsBySupplierAsync(user.Id);
            return View(stockItems);
        }

        [Authorize(Roles = SD.Role_Supplier)]
        public IActionResult CreateStockItem()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_Supplier)]
        public async Task<IActionResult> CreateStockItem(StockItem stockItem, IFormFile image)
        {
            //if (ModelState.IsValid)
            //{
                if (image != null && image.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        image.CopyTo(memoryStream);
                        stockItem.ImageUrl = memoryStream.ToArray();
                    }
                }
                var user = await _userManager.GetUserAsync(User);
                stockItem.SupplierId = user.Id;
                await _stockItemService.CreateStockItemAsync(stockItem);
                return RedirectToAction(nameof(Dashboard));
            //}
            //return View(stockItem);
        }

        // Add Edit, Delete, and other CRUD operations for StockItems
    }
}
