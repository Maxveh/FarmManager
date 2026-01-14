using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmManager.Models
{
    //public class CartItem
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string UserId { get; set; }

    //    public int StockItemId { get; set; }
    //    public StockItem StockItem { get; set; }
    //    public int Quantity { get; set; }

    //   
    //}

    //public class CartItem
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public int ShoppingCartId { get; set; }
    //    public int StockItemId { get; set; }
    //    public int Quantity { get; set; }

    //    [ForeignKey("ShoppingCartId")]
    //    public ShoppingCart ShoppingCart { get; set; }

    //    [ForeignKey("StockItemId")]
    //    public StockItem StockItem { get; set; }


    //}

    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        public int ShoppingCartId { get; set; }

        [ForeignKey("ShoppingCartId")]
        public virtual ShoppingCart ShoppingCart { get; set; }

        public int StockItemId { get; set; }

        [ForeignKey("StockItemId")]
        public virtual StockItem StockItem { get; set; }

        public int Quantity { get; set; }
    }
}
