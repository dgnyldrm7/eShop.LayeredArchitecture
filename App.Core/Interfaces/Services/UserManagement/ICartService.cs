using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface ICartService
    {
        Task<IEnumerable<Cart>> GetAllCartsAsync();
        Task<IQueryable<Cart>> GetQueryableCartsAsync();
        Task<Cart?> GetCartByIdAsync(int id);
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task<Cart?> GetCartBySessionIdAsync(string sessionId);


        Task AddCartAsync(int productId, int? optionId = null, decimal? price = null, int quantity = 1);

        Task AddGuestCartAsync(string sessionId, int productId, int? optionId, decimal? price, int quantity);

        Task MergeGuestCartAsync(string userId, string sessionId);

        Task<Cart?> GetCurrentCartAsync(string? userId, string? sessionId);


        Task<CartSummaryDto> GetCartSummaryAsync(string? sessionId, string? couponCode);



        Task UpdateCartAsync(Cart cart);
        Task DeleteCartAsync(string? userId, string? sessionId);
    }
}
