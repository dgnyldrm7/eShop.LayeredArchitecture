using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;
using App.Core.Entities.ReturnManagment;

namespace App.Core.Entities.OrderManagment
{
    public class OrderItem : EntityBase<int>
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }

        public int? SelectedProductAttributeOptionId { get; set; } = new();
        public ReturnRequest? ReturnRequest { get; set; }
    }
}    