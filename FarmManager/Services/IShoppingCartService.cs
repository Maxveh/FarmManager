using FarmManager.Data;
using FarmManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Services
{
    public interface IShoppingCartService
    {
        Task<ShoppingCart> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, int stockItemId, int quantity);
        Task UpdateCartItemQuantityAsync(string userId, int cartItemId, int quantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
    }

    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _context;

        public ShoppingCartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ShoppingCart> GetCartAsync(string userId)
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .ThenInclude(i => i.StockItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new ShoppingCart { UserId = userId };
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }



        public async Task AddToCartAsync(string userId, int stockItemId, int quantity)
        {
            var cart = await GetCartAsync(userId);

            var existingCartItem = cart.Items.FirstOrDefault(ci => ci.StockItemId == stockItemId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
                _context.Update(existingCartItem);
            }
            else
            {
                var newCartItem = new CartItem
                {
                    ShoppingCartId = cart.Id,
                    StockItemId = stockItemId,
                    Quantity = quantity
                };
                cart.Items.Add(newCartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemQuantityAsync(string userId, int cartItemId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);

            if (item != null)
            {
                item.Quantity = quantity;
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);

            if (item != null)
            {
                cart.Items.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await GetCartAsync(userId);
            cart.Items.Clear();
            await _context.SaveChangesAsync();
        }
    }
}
