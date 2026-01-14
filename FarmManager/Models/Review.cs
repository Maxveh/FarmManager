using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public int StockItemId { get; set; }
        public StockItem StockItem { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
