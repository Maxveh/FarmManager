using FarmManager.Data;
using FarmManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Services
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllOrdersAsync();
        Task<List<Order>> GetOrdersByUserAsync(string userId);
        Task<Order> GetOrderAsync(int id);
        Task<int> CreateOrderAsync(Order order);
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
    }

    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .ThenInclude(i => i.StockItem)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                .ThenInclude(i => i.StockItem)
                .ToListAsync();
        }

        public async Task<Order> GetOrderAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .ThenInclude(i => i.StockItem)
                .FirstOrDefaultAsync(o => o.Id == id);
        }


        public async Task<int> CreateOrderAsync(Order order)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _context.ShoppingCarts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.StockItem)
                    .FirstOrDefaultAsync(c => c.UserId == order.UserId);

                if (cart != null)
                {
                    order.Items = cart.Items.Select(i => new OrderItem
                    {
                        StockItemId = i.StockItemId,
                        Quantity = i.Quantity,
                        PriceAtPurchase = i.StockItem.Price
                    }).ToList();

                    order.TotalAmount = order.Items.Sum(i => i.Quantity * i.PriceAtPurchase);
                    order.Status = OrderStatus.Pending;
                    order.OrderDate = DateTime.UtcNow;
                    order.TrackingNumber = GenerateTrackingNumber();

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    // Update stock quantities
                    foreach (var item in order.Items)
                    {
                        var stockItem = await _context.StockItems.FindAsync(item.StockItemId);
                        if (stockItem != null)
                        {
                            stockItem.QuantityInStock -= item.Quantity;
                            _context.Entry(stockItem).State = EntityState.Modified;
                        }
                    }

                    // Clear the shopping cart
                    _context.CartItems.RemoveRange(cart.Items);
                    cart.Items.Clear();  // Clear the navigation property
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                    return order.Id;
                }

                await transaction.RollbackAsync();
                return -1; // Indicate failure
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw; // Re-throw the exception to be handled by the caller
            }
        }



        private string GenerateTrackingNumber()
        {
            // Example: A unique identifier, like a GUID (or implement your own logic)
            return Guid.NewGuid().ToString().ToUpper().Replace("-", "").Substring(0, 10);
        }

        public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                if (status == OrderStatus.Delivered)
                {
                    order.DeliveryDate = DateTime.UtcNow;
                }
                await _context.SaveChangesAsync();
            }
        }
    }
}
