using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;

namespace App.Core.Entities.UserManagment
{
    public class CartItem : EntityBase<int>
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }

        //Masa örtüsü için özel bir alan!
        public int? ProductAttributeOptionId { get; set; } // nullable çünkü bazı ürünlerde olmayacak
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public Product? Product { get; set; }
        public Cart? Cart { get; set; }
    }
}