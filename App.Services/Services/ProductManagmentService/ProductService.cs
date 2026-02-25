using App.Core.DTOs.Product;
using App.Core.Entities.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Iyzipay.Model.V2.Subscription;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Services.Services.ProductManagmentService
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IGenericRepository<Core.Entities.ProductManagment.Product> _productRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<ProductAttributePrice> _productAttributePriceRepository;
        private readonly IGenericRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IGenericRepository<ProductAttributeOption> _productAttributeOptionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            ILogger<ProductService> logger,
            IUnitOfWork unitOfWork,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<ProductAttributePrice> productAttributePriceRepository,
            IGenericRepository<ProductAttributeValue> productAttributeValueRepository,
            IGenericRepository<ProductAttributeOption> productAttributeOptionRepository)
        {
            _productRepository = productRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
            _productAttributePriceRepository = productAttributePriceRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productAttributeOptionRepository = productAttributeOptionRepository;
        }


        private string SlugForProduct(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return string.Empty;

            // Türkçe karakterleri İngilizce'ye çevir
            string normalized = productName
                .ToLower(new CultureInfo("tr-TR"))
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u");

            // Unicode normalization (örneğin aksanlı harfler için)
            normalized = normalized.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var ch in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(ch);
                }
            }

            string slug = builder.ToString();

            // Alfasayısal karakterler ve tire dışında her şeyi kaldır
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");

            // Boşlukları tire ile değiştir
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');

            return slug;
        }


        //Ürünün tüm özelliklerini güncellemeye yarar!
        public async Task UpdateProductAllFeatureAsync(UpdateAllProductFeatureDto dto, int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId)
                ?? throw new Exception("Product not found!");

            var categoryId = product.CategoryId;

            // 1) Temel alanlar
            product.Name = dto.Name ?? product.Name;
            product.Description = dto.Description ?? product.Description;
            product.BranName = dto.BrandName ?? product.BranName;
            product.RegularPrice = dto.RegularPrice > 0 ? dto.RegularPrice : product.RegularPrice;
            product.DiscountPrice = dto.DiscountPrice > 0 ? dto.DiscountPrice : product.DiscountPrice;
            product.Stock = dto.Stock > 0 ? dto.Stock : product.Stock;
            product.IsShippingFree = dto.IsShippingFree;

            _productRepository.Update(product);

            // 2) Sadece TEXTIL kategori varyant işlemleri
            if (categoryId == 1)
            {
                // 2.1 - Mevcut fiyatları çek
                var existingPrices = (await _productAttributePriceRepository.GetAllAsync())
                    .Where(x => x.ProductId == productId)
                    .ToList();

                // 2.2 - Fiyat güncellemeleri
                if (dto.AttributePrices != null)
                {
                    // UPDATE & ADD
                    foreach (var item in dto.AttributePrices)
                    {
                        var exist = existingPrices
                            .FirstOrDefault(x => x.ProductAttributeOptionId == item.ProductAttributeOptionId);

                        if (exist == null)
                        {
                            _productAttributePriceRepository.Add(new ProductAttributePrice
                            {
                                ProductId = productId,
                                ProductAttributeOptionId = item.ProductAttributeOptionId,
                                Price = item.Price
                            });
                        }
                        else
                        {
                            if (exist.Price != item.Price)
                            {
                                exist.Price = item.Price;
                                _productAttributePriceRepository.Update(exist);
                            }
                        }
                    }
                }

                // 2.3 - Yeni varyant ekleme
                if (dto.NewVariants != null)
                {
                    foreach (var v in dto.NewVariants)
                    {
                        var option = new ProductAttributeOption
                        {
                            ProductAttributeId = 2, // veya ilgili attribute Id
                            Value = v.Value
                        };

                        _productAttributeOptionRepository.Add(option);
                        await _unitOfWork.SaveChangesAsync();

                        var price = new ProductAttributePrice
                        {
                            ProductId = productId,
                            ProductAttributeOptionId = option.Id,
                            Price = v.Price
                        };

                        _productAttributePriceRepository.Add(price);

                        var attributeValue = new ProductAttributeValue
                        {
                            ProductId = productId,
                            ProductAttributeOptionId = option.Id,
                            ProductAttributeId = 2
                        };

                        _productAttributeValueRepository.Add(attributeValue);
                    }
                }


                // 2.4 - Variant Silme
                if (dto.DeletedVariantOptionIds != null)
                {
                    foreach (var optId in dto.DeletedVariantOptionIds)
                    {
                        var price = existingPrices.FirstOrDefault(x => x.ProductAttributeOptionId == optId);
                        if (price != null)
                            _productAttributePriceRepository.Delete(price.Id);

                        var attrVal = (await _productAttributeValueRepository.GetAllAsync())
                            .FirstOrDefault(x => x.ProductAttributeOptionId == optId && x.ProductId == productId);
                        if (attrVal != null)
                            _productAttributeValueRepository.Delete(attrVal.Id);

                         _productAttributeOptionRepository.Delete(optId);
                    }
                }

            }

            await _unitOfWork.SaveChangesAsync();
        }




        public async Task<IEnumerable<Core.Entities.ProductManagment.Product>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.OrderByDescending(x => x.Id);
        }

        public async Task<Core.Entities.ProductManagment.Product?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task UpdateProductAsync(Core.Entities.ProductManagment.Product product)
        {
            _productRepository.Update(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            _productRepository.Delete(id);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<Core.Entities.ProductManagment.Product>> GetDiscountedProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Where(p => p.DiscountPrice > 0 && p.DiscountPrice < p.RegularPrice);
        }

        public async Task<IEnumerable<HotDealProductDto>> GetHotDealProductsAsync(int take = 20)
        {
            var queryable = await _productRepository.GetQueryable();
            var query = queryable
                .Where(p => p.IsActive && p.DiscountPrice > 0 && p.DiscountPrice < p.RegularPrice)
                .Include(p => p.Ratings)
                .OrderByDescending(p => p.CreatedAt)
                .Take(take);

            var products = await query.ToListAsync();

            var hotDealProducts = products.Select(p => new HotDealProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsActive = p.IsActive,
                AverageRating = p.Ratings?.Any() == true ? Convert.ToInt32(p.Ratings.Average(r => r.Score)) : 0,
                RatingCount = p.Ratings?.Count ?? 0,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            }).ToList();

            return hotDealProducts;
        }



        public async Task<IEnumerable<AllProductDto>> GetAllProductsForViewComponentAsync(int take = 5)
        {
            var querayble = await _productRepository.GetQueryable();

            var products = await querayble
                .Where(x => x.IsActive)
                .Include(x => x.Category)
                .OrderBy(x => Guid.NewGuid())
                .Take(take)
                .ToListAsync();

            var allProducts = products.Select(p => new AllProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Category = p.Category!.Name,
                CategoryId = p.CategoryId,
                Stock = p.Stock,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            }).ToList();

            return allProducts;
        }



        public async Task<IEnumerable<AllProductDto>> GetFourProductForBannerViewComponent(int take = 4)
        {
            var querayble = await _productRepository.GetQueryable();

            var fourProducts = await querayble
                .Include(x => x.Category)
                .Where(x => x.IsActive && x.Category!.Name == "Oda Kokusu")
                .OrderBy(x => Guid.NewGuid())
                .Take(take)
                .ToListAsync();

            var result = fourProducts.Select(p => new AllProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            }).ToList();

            return result;
        }





        public async Task AddProductAsync(Core.Entities.ProductManagment.Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            _productRepository.Add(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task<IQueryable<_Product>> GetQueryableProductAsync()
        {
            var result = _productRepository.GetQueryable();

            return result;
        }

        //Slug'a göre product getirme işlemi!
        public async Task<_Product?> GetProductBySlugAsync(string slug)
        {
            var productQuery = await GetQueryableProductAsync();

            var product = await productQuery.FirstOrDefaultAsync(x => x.Slug == slug);

            return product;
        }


        public async Task<IEnumerable<AllProductDto>> SearchProductsAsync(string keyword)
        {
            var queryable = await _productRepository.GetQueryable();

            return await queryable
                .Where(x => x.IsActive && x.Name.Contains(keyword))
                .Select(x => new AllProductDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CreatedDate = (DateTime)x.CreatedAt!,
                    DiscountPrice = x.DiscountPrice,
                    FirstPhotoUrl = x.FirstPhotoUrl,
                    IsActive = x.IsActive,
                    RegularPrice = x.RegularPrice,
                    Slug = x.Slug,
                    Stock = x.Stock                    
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<AllProductDto>> GetPagedProductsAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 8;

            int skip = (page - 1) * pageSize;

            var queryable = await _productRepository.GetQueryable();

            var products = await queryable
                .Where(x => x.IsActive)
                .Include(x => x.Category)
                .OrderByDescending(x => x.CreatedAt) // en güncel önce
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            var result = products.Select(p => new AllProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                Category = p.Category.Name,
                CategoryId = p.CategoryId,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            });

            return result;
        }


        public async Task<(IEnumerable<AllProductDto>, int totalCount)> GetProductsWithCategoryAsync(string categorySlug,int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 8;
            if (string.IsNullOrEmpty(categorySlug))
                return (Enumerable.Empty<AllProductDto>(), 0);

            int skip = (page - 1) * pageSize;

            var queryable = await _productRepository.GetQueryable();

            // Total count burada alınır
            int totalCount = await queryable
                .Where(x => x.IsActive && x.Category!.Slug == categorySlug)
                .CountAsync();

            // Sayfalı ürünler
            var products = await queryable
                .Include(x => x.Category)
                .Where(x => x.IsActive && x.Category!.Slug == categorySlug)
                .OrderByDescending(x => x.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            var result = products.Select(p => new AllProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                Category = p.Category!.Name!,
                CategoryId = p.CategoryId,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            });

            return (result, totalCount);
        }

        public async Task<(IEnumerable<AllProductDto>, int totalCount)> GetProductsWithLoadAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 8;

            int skip = (page - 1) * pageSize;

            var queryable = await _productRepository.GetQueryable();

            // Total count burada alınır
            int totalCount = await queryable
                .Where(x => x.IsActive)
                .CountAsync();

            // Sayfalı ürünler
            var products = await queryable
                .Include(x => x.Category)
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            var result = products.Select(p => new AllProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                Category = p.Category!.Name!,
                CategoryId = p.CategoryId,
                FirstPhotoUrl = p.FirstPhotoUrl,
                RegularPrice = p.RegularPrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedAt ?? DateTime.UtcNow
            });

            return (result, totalCount);
        }
    }
}