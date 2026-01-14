using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int StockItemId { get; set; }
        public StockItem StockItem { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
    }
}
