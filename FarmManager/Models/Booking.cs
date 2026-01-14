using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        public int VetBookingSlotId { get; set; }
        public VetBookingSlot VetBookingSlot { get; set; }
        public string FarmManagerId { get; set; }
        public IdentityUser FarmManager { get; set; }
        public List<BookingService> Services { get; set; }
        public decimal TotalCost { get; set; }
        public bool IsPaid { get; set; }
        public string ConfirmationCode { get; set; }
        
        public DateTime ConfirmationDate { get; set; }

        public BookingStatus Status { get; set; }
    }

    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }
}
