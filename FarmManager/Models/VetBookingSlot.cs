using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class VetBookingSlot
    {
        [Key]
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string VetId { get; set; }
        public ApplicationUser Vet { get; set; }
        public bool IsBooked { get; set; }
        public BookingFrequency Frequency { get; set; }
    }
    public enum BookingFrequency
    {
        Daily,
        Weekly,
        Monthly
    }
}
