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

    public class StoreController : Controller
    {
        private readonly IStockItemService _stockItemService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public StoreController(IStockItemService stockItemService, IShoppingCartService shoppingCartService, ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _stockItemService = stockItemService;
            _shoppingCartService = shoppingCartService;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var stockItems = await _stockItemService.GetAllStockItemsAsync();
            return View(stockItems);
        }

        //[HttpGet]
        //public async Task<IActionResult> GetCartItems()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var cartItems = await _context.CartItems
        //        .Include(ci => ci.StockItem)
        //        .Select(ci => new {
        //            ci.Id,
        //            ci.StockItem.Name,
        //            ci.Quantity,
        //            Price = ci.StockItem.Price,
        //            TotalPrice = ci.Quantity * ci.StockItem.Price
        //        })
        //        .ToListAsync();

        //    var totalPrice = cartItems.Sum(ci => ci.TotalPrice);

        //    return Json(new
        //    {
        //        cartItems = cartItems,
        //        totalPrice = totalPrice,
        //        cartItemCount = cartItems.Sum(ci => ci.Quantity)
        //    });
        //}

        [HttpGet]
        public async Task<IActionResult> GetCartItems()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _shoppingCartService.GetCartAsync(userId);
            var cartItems = cart.Items.Select(ci => new {
                ci.Id,
                ci.StockItem.Name,
                ci.Quantity,
                Price = ci.StockItem.Price,
                TotalPrice = ci.Quantity * ci.StockItem.Price
            }).ToList();
            var totalPrice = cartItems.Sum(ci => ci.TotalPrice);
            return Json(new
            {
                cartItems = cartItems,
                totalPrice = totalPrice,
                cartItemCount = cartItems.Sum(ci => ci.Quantity)
            });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddToCart(int stockItemId, int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var stock = await _context.StockItems.FindAsync(stockItemId);
            if (stock == null)
            {
                return Json(new { success = false, message = "Item not found" });
            }

            await _shoppingCartService.AddToCartAsync(userId, stockItemId, quantity);

            return Json(new
            {
                success = true,
                message = $"{stock.Name} added to cart"
            });
        }


        [Authorize]
        public async Task<IActionResult> Cart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _shoppingCartService.GetCartAsync(userId);
            return View(cart);
        }
    }

}
