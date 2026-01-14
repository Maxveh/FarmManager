using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class VaccineType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
    }

    public class CheckupType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
    }
}
