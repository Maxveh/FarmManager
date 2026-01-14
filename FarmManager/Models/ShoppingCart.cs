using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmManager.Models
{
    //public class ShoppingCart
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string UserId { get; set; }
    //    public List<CartItem> Items { get; set; } = new List<CartItem>();
    //}

    //public class ShoppingCart
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string? UserId { get; set; }
    //    public List<CartItem> Items { get; set; } = new List<CartItem>();

    //    [ForeignKey("UserId")]
    //    public ApplicationUser? User { get; set; }
    //}
    public class ShoppingCart
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
