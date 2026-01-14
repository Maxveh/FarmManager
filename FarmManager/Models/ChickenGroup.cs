using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class ChickenGroup
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; } // e.g., Chicks, Layers, Broilers
        public int? Quantity { get; set; }
        public int? AgeInWeeks { get; set; }
    }
}
