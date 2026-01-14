using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmManager.Models
{
    //public class StockItem
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Description { get; set; }
    //    public decimal Price { get; set; }
    //    public int QuantityInStock { get; set; }
    //    public byte[] ImageUrl { get; set; }
    //    public string SupplierId { get; set; }
    //    public IdentityUser Supplier { get; set; }
    //}
    public class StockItem
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public byte[] ImageUrl { get; set; }
        public string SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public IdentityUser Supplier { get; set; }
    }
}
