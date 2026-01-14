using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class FeedingSchedule
    {
        [Key]
        public int Id { get; set; }
        public int? ChickenGroupId { get; set; }
        public ChickenGroup? ChickenGroup { get; set; }
        public int? FeedId { get; set; }
        public Feed? Feed { get; set; }
        public string? Frequency { get; set; } // Daily, Weekly, Monthly
        public decimal? QuantityPerFeeding { get; set; }
        public string? Unit { get; set; }
    }
}
