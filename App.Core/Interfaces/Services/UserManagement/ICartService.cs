using App.Core.Entities.UserManagment;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface ICartService
    {
        Task<IEnumerable<Cart>> GetAllCartsAsync();
        Task<IQueryable<Cart>> GetQueryableCartsAsync();
        Task<Cart?> GetCartByIdAsync(int id);
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task AddCartAsync(int productId, int? optionId = null, decimal? price = null, int quantity = 1);
        Task UpdateCartAsync(Cart cart);
        Task DeleteCartAsync(string userId);
    }
}
