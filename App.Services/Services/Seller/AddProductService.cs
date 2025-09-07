using App.Core.DTOs.Attributes;
using App.Core.DTOs.Product;
using App.Core.Entities.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.AspNetCore.Http;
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
        private readonly IProductPhotoService photoService;
        private readonly IProductPriceService productPriceService;

        public AddProductService(IProductService productService, IProductAttribute productAttribute, IProductAttributeOption productAttributeOption, IProductAttributeValue productAttributeValue, IUnitOfWork unitOfWork, ICategoryService categoryService, IProductPhotoService photoService, IProductPriceService productPriceService)
        {
            this.productService = productService;
            _productAttribute = productAttribute;
            _productAttributeOption = productAttributeOption;
            _productAttributeValue = productAttributeValue;
            this.unitOfWork = unitOfWork;
            this.categoryService = categoryService;
            this.photoService = photoService;
            this.productPriceService = productPriceService;
        }

        //Attribute ekleme sistemi!
        public async Task AddAttributeForProduct(_Product product, IEnumerable<ProductSizePriceDto> sizePriceList)
        {
            foreach (var sp in sizePriceList)
            {
                foreach (var size in sp.SizeOptions)
                {
                    // 1) Her ölçü için ProductAttributeOption ekle
                    var productAttributeOption = new ProductAttributeOption
                    {
                        ProductAttributeId = 2,
                        Value = size
                    };
                    await _productAttributeOption.AddProductAttributeOptionAsync(productAttributeOption);
                    await unitOfWork.SaveChangesAsync();

                    // 2) ProductAttributeValue ile ilişkilendir
                    var productAttributeValue = new ProductAttributeValue
                    {
                        ProductId = product.Id,
                        ProductAttributeId = 2,
                        ProductAttributeOptionId = productAttributeOption.Id
                    };
                    await _productAttributeValue.AddProductAttributeValueAsync(productAttributeValue);

                    // 3) Her ölçüye fiyat ekle
                    var attributePrice = new ProductAttributePrice
                    {
                        ProductId = product.Id,
                        ProductAttributeOptionId = productAttributeOption.Id,
                        Price = sp.Price
                    };
                    await productPriceService.AddProductPriceAsync(attributePrice);
                }
            }
        }


        //Ürün için görsel kaydetme yolu!
        public async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Dosya bulunamadı");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Shopwwwroot", "productPhotos");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/Shopwwwroot/productPhotos/{uniqueFileName}";
        }

        //Ürün ekleme!
        public async Task AddProduct(AddProductForAdminDto dto)
        {
            var _product = await productService.GetProductByIdAsync(dto.Product.Id);

            if (_product != null)
            {
                throw new NullReferenceException("Böyle bir ürün zaten var!");
            }            

            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                var firstPhotoUrl = await SaveImageAsync(dto.FirstPhoto);

                dto.Product.FirstPhotoUrl = firstPhotoUrl;

                dto.Product.Slug = GenerateSlug(dto.Product.Name);

                await productService.AddProductAsync(dto.Product);

                //Gelen ProductPhoro, birden fazla ifadeleri eklendi!
                foreach(var photo in dto.Photos)
                {
                    var photoUrl = await SaveImageAsync(photo);

                    var productPhoto = new ProductPhoto
                    {
                        Url = photoUrl,
                        ProductId = dto.Product.Id,
                    };

                    await photoService.AddProductPhotoAsync(productPhoto);
                }

                await unitOfWork.SaveChangesAsync();

                var category = await categoryService.GetCategoryByIdAsync(dto.Product.CategoryId);

                if(category!.Name == "Tekstil")
                {

                    await AddAttributeForProduct(dto.Product, dto.ProductAttribute.SizePrice);

                    await unitOfWork.SaveChangesAsync();
                }
                else
                {
                    string oneSize = "Farklı bir özellik";
                    decimal test = 5;

                    await AddAttributeForProduct(dto.Product, dto.ProductAttribute.SizePrice);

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


        //Yüklenen ürün için slug üretiyor!
        private string GenerateSlug(string name)
        {
            // Türkçe karakterleri değiştir
            name = name.Replace("ı", "i").Replace("İ", "i")
                       .Replace("ş", "s").Replace("Ş", "s")
                       .Replace("ç", "c").Replace("Ç", "c")
                       .Replace("ü", "u").Replace("Ü", "u")
                       .Replace("ö", "o").Replace("Ö", "o")
                       .Replace("ğ", "g").Replace("Ğ", "g");

            // Küçük harfe çevir
            name = name.ToLowerInvariant();

            // Harf, rakam ve tire dışında kalanları sil
            name = System.Text.RegularExpressions.Regex.Replace(name, @"[^a-z0-9\s-]", "");

            // Boşlukları tire ile değiştir
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s+", "-").Trim('-');

            // Arka arkaya gelen tireleri tek tireye indir
            name = System.Text.RegularExpressions.Regex.Replace(name, @"-+", "-");

            return name;
        }

    }
}