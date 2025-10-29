using App.Core.Entities.OrderManagment;

namespace App.Core.Interfaces.Services.OrderManagement
{
    public interface IShippingService
    {
        Task<IEnumerable<Shipping>> GetAllShippingsAsync();
        Task<Shipping?> GetShippingByIdAsync(int id);
        Task AddShippingAsync(Shipping shipping);
        Task UpdateShippingAsync(Shipping shipping);
        Task DeleteShippingAsync(int id);
        Task<Shipping?> GetShippingByTrackingNumberAsync(string trackingNumber, string email);
    }
}
