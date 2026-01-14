using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string ShippingAddress { get; set; }
        public string TrackingNumber { get; set; }
        public string? TransactionId { get; set; }
        public string? ConfirmationPin { get; set; }

        // Navigation properties for DriverAssign and Signature
        public ICollection<DriverAssign>? DriverAssigns { get; set; } = new List<DriverAssign>();
        public ICollection<Signature>? Signatures { get; set; } = new List<Signature>();

        //public bool IsPickup { get; set; }
        //public string? City { get; set; }
        //public string? PostalCode { get; set; }
        //public DateTime? PickupDate { get; set; }

    }
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        OutForDelivery,
        Delivered,
        Cancelled
    }

}
