using FarmManager.Data;
using FarmManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Services
{
    public interface IStockItemService
    {
        Task<List<StockItem>> GetAllStockItemsAsync();
        Task<List<StockItem>> GetStockItemsBySupplierAsync(string supplierId);
        Task<StockItem> GetStockItemAsync(int id);
        System.Threading.Tasks.Task CreateStockItemAsync(StockItem stockItem);
        System.Threading.Tasks.Task UpdateStockItemAsync(StockItem stockItem);
        System.Threading.Tasks.Task DeleteStockItemAsync(int id);
    }

    public class StockItemService : IStockItemService
    {
        private readonly ApplicationDbContext _context;

        public StockItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StockItem>> GetAllStockItemsAsync()
        {
            return await _context.StockItems.ToListAsync();
        }

        public async Task<List<StockItem>> GetStockItemsBySupplierAsync(string supplierId)
        {
            return await _context.StockItems
                .Where(si => si.SupplierId == supplierId)
                .ToListAsync();
        }

        public async Task<StockItem> GetStockItemAsync(int id)
        {
            return await _context.StockItems.FindAsync(id);
        }

        public async System.Threading.Tasks.Task CreateStockItemAsync(StockItem stockItem)
        {
            _context.StockItems.Add(stockItem);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task UpdateStockItemAsync(StockItem stockItem)
        {
            _context.Entry(stockItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteStockItemAsync(int id)
        {
            var stockItem = await _context.StockItems.FindAsync(id);
            if (stockItem != null)
            {
                _context.StockItems.Remove(stockItem);
                await _context.SaveChangesAsync();
            }
        }
    }
}
