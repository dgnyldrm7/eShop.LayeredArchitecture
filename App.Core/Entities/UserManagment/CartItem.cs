using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;

namespace App.Core.Entities.UserManagment
{
    public class CartItem : EntityBase<int>
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string? SelectedVariant { get; set; } //90x90 İlgili masa örtüsü için seçilir!
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public Product? Product { get; set; }
        public Cart? Cart { get; set; }
    }
}