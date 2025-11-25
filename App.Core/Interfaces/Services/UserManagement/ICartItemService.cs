using App.Core.Entities.UserManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface ICartItemService
    {
        Task<IEnumerable<CartItem>> GetAllCartItemsAsync();
        Task<IQueryable<CartItem>> GetQueryableCartItemsAsync();
        Task<CartItem?> GetCartItemByIdAsync(int id);
        Task AddCartItemAsync(CartItem cartItem);
        Task UpdateCartItemAsync(CartItem cartItem);
        Task DeleteCartItemAsync(int id);
        Task<int> GetCartItemCountAsync();
        Task<int> GetCartItemCountBySessionIdAsync(string sessionId);
    }
}
