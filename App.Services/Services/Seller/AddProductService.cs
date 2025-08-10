using App.Core.DTOs.Attributes;
using App.Core.Entities.Attributes;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Services.Services.Seller
{
    public class AddProductService : IAddProductService
    {
        private readonly IProductAttribute _productAttribute;
        private readonly IProductAttributeOption _productAttributeOption;
        private readonly IProductAttributeValue _productAttributeValue;
        private readonly IProductService productService;
        private readonly IUnitOfWork unitOfWork;

        public AddProductService(IProductService productService, IProductAttribute productAttribute, IProductAttributeOption productAttributeOption, IProductAttributeValue productAttributeValue, IUnitOfWork unitOfWork)
        {
            this.productService = productService;
            _productAttribute = productAttribute;
            _productAttributeOption = productAttributeOption;
            _productAttributeValue = productAttributeValue;
            this.unitOfWork = unitOfWork;
        }

        public async Task AddAttributeForProduct(_Product product, int productAttributeId, IEnumerable<string>? sizes)
        {
            var productAttributeOption = new ProductAttributeOption
            {
                ProductAttributeId = productAttributeId,
                Value = string.Join(", ", sizes)
            };
            await _productAttributeOption.AddProductAttributeOptionAsync(productAttributeOption);

            var productAttributeValue = new ProductAttributeValue
            {
                ProductId = product.Id,
                ProductAttributeId = productAttributeId,
                ProductAttributeOptionId = productAttributeOption.Id
            };
            await _productAttributeValue.AddProductAttributeValueAsync(productAttributeValue);
        }


        public async Task Add(_Product product, ProductAttributeDto attribute)
        {
            var _product = await productService.GetProductByIdAsync(product.Id);

            if (_product != null)
            {
                throw new NullReferenceException("Böyle bir ürün zaten var!");
            }

            var category = _product!.Category;

            if(category == null)
            {
                throw new NullReferenceException("Ürünün kategorisi olmadan yükleme yapılamaz!");
            }
            

            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {

                if(category!.Name == "Tekstil")
                {
                    var input = "100x140, 145x152, 100x780"; //BURAYI FORMDAN YAKALICAZ! Sonra düzenlecenek

                    var sizeList = input.Split(',')
                            .Select(s => s.Trim())
                            .ToList();

                    foreach(var size in sizeList)
                    {
                        await AddAttributeForProduct(_product, 2, new List<string> { size });
                    }

                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    string oneSize = "100x140";

                    await AddAttributeForProduct(_product, 2, new List<string> { oneSize });

                    await unitOfWork.SaveChangesAsync();
                }

                await unitOfWork.CommitAsync(CancellationToken.None);

            }
            catch(Exception ex)
            {

                await unitOfWork.RollbackAsync(CancellationToken.None);
                
                throw;
            }

        }

    }
}
