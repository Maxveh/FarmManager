using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class BookingService
    {
        [Key]
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public int? VaccineTypeId { get; set; }
        public VaccineType VaccineType { get; set; }
        public int? CheckupTypeId { get; set; }
        public CheckupType CheckupType { get; set; }
        public int AnimalCount { get; set; }
    }
}
