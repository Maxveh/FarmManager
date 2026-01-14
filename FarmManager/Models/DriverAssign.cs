using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class DriverAssign
    {
        [Key]
        public int DriverAssignId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public string? InspectorId { get; set; }
        public IdentityUser? Inspector { get; set; }

        public DriverStatus Status { get; set; }
        public DateTime SubmittedOn { get; set; }
        public ICollection<Signature> Signatures { get; set; } = new List<Signature>();
    }
    public enum DriverStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class DriverAssignConfirmationViewModel
    {
        public int OrderId { get; set; }
        public string InspectorId { get; set; }
        public Order OrderDetails { get; set; }
        public IdentityUser InspectorDetails { get; set; }
    }
}
