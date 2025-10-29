using App.Core.DTOs.Product;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Services.Services.ProductManagmentService
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IGenericRepository<Core.Entities.ProductManagment.Product> _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            ILogger<ProductService> logger,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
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



        public async Task<IEnumerable<AllProductDto>> GetAllProductsForViewComponentAsync(int take = 6)
        {
            var querayble = await _productRepository.GetQueryable();

            var products = await querayble
                .Where(x => x.IsActive)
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

    }
}