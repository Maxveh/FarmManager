using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{

    public class Feed
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; } // e.g., Starter, Grower, Finisher
        public decimal? QuantityAvailable { get; set; }
        public string? Unit { get; set; } // e.g., kg, lbs
        public decimal? AlertThreshold { get; set; }
    }
}
