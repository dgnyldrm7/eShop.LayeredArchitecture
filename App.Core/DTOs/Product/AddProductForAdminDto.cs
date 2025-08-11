using App.Core.DTOs.Attributes;
using Microsoft.AspNetCore.Http;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Core.DTOs.Product
{
    public class AddProductForAdminDto
    {
        public _Product Product { get; set; } = default!;
        public ProductAttributeDto ProductAttribute { get; set; } = new();
        public IFormFile FirstPhoto { get; set; } = default!;
        public List<IFormFile> Photos { get; set; } = new();
    }
}