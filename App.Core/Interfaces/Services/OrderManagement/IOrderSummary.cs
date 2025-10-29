using App.Core.DTOs.Order;

namespace App.Core.Interfaces.Services.OrderManagement
{
    public interface IOrderSummary
    {
        Task<List<OrderSummaryDto>> GetOrderSummaryAsync();
    }
}