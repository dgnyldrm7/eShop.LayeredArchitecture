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
        private readonly ICategoryService categoryService;
        private readonly IUnitOfWork unitOfWork;

        public AddProductService(IProductService productService, IProductAttribute productAttribute, IProductAttributeOption productAttributeOption, IProductAttributeValue productAttributeValue, IUnitOfWork unitOfWork, ICategoryService categoryService)
        {
            this.productService = productService;
            _productAttribute = productAttribute;
            _productAttributeOption = productAttributeOption;
            _productAttributeValue = productAttributeValue;
            this.unitOfWork = unitOfWork;
            this.categoryService = categoryService;
        }

        public async Task AddAttributeForProduct(_Product product, IEnumerable<string>? sizes)
        {
            var productAttributeOption = new ProductAttributeOption
            {
                ProductAttributeId = 2,
                Value = string.Join(", ", sizes!)
            };
            await _productAttributeOption.AddProductAttributeOptionAsync(productAttributeOption);
            await unitOfWork.SaveChangesAsync();

            var productAttributeValue = new ProductAttributeValue
            {
                ProductId = product.Id,
                ProductAttributeId = 2,
                ProductAttributeOptionId = productAttributeOption.Id
            };
            await _productAttributeValue.AddProductAttributeValueAsync(productAttributeValue);

        }


        public async Task AddProduct(_Product product,ProductAttributeDto productAttributeDto)
        {
            var _product = await productService.GetProductByIdAsync(product.Id);

            if (_product != null)
            {
                throw new NullReferenceException("Böyle bir ürün zaten var!");
            }
            

            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                await productService.AddProductAsync(product);

                var category = await categoryService.GetCategoryByIdAsync(product.CategoryId);

                if(category!.Name == "Tekstil")
                {
                    var input = "100x140, 145x152, 100x780"; //BURAYI FORMDAN YAKALICAZ! Sonra düzenlecenek

                    var sizeList = input.Split(',')
                            .Select(s => s.Trim())
                            .ToList();

                    foreach(var size in sizeList)
                    {
                        await AddAttributeForProduct(product, new List<string> { size });
                    }

                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    string oneSize = "100x140";

                    await AddAttributeForProduct(product, new List<string> { oneSize });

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
