using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class Signature
    {
        [Key]
        public int Id { get; set; }
        public int DriverAssignId { get; set; }
        public DriverAssign DriverAssign { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public string SignatureData { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool SentToAdmin { get; set; }
        public DateTime? SentToAdminAt { get; set; }
        public bool AdminConfirmed { get; set; }
        public DateTime? AdminConfirmedAt { get; set; }
    }
}
