using App.Core.Entities.OrderManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.OrderManagement
{
    public interface IShippingService
    {
        Task<IEnumerable<Shipping>> GetAllShippingsAsync();
        Task<Shipping?> GetShippingByIdAsync(int id);
        Task AddShippingAsync(Shipping shipping);
        Task UpdateShippingAsync(Shipping shipping);
        Task DeleteShippingAsync(int id);
    }
}
