using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class CategoryService : ICategoryService
    {
        private readonly ILogger<CategoryService> _logger;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(
            IGenericRepository<Category> categoryRepository,
            ILogger<CategoryService> logger,
            IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }

        public async Task AddCategoryAsync(Category category)
        {
            _categoryRepository.Add(category);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            _categoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            _categoryRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}