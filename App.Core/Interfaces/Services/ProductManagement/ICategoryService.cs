using App.Core.Entities.ProductManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.ProductManagement
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
    }
}