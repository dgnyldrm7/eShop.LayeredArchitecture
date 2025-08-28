using App.Core.Entities.ReturnManagment;

namespace App.Core.Interfaces.Services.ReturnRequestManagment
{
    public interface IReturnRequestService
    {
        Task<IEnumerable<ReturnRequest>> GetAllReturnRequestsAsync();
        Task<ReturnRequest?> GetReturnRequestByIdAsync(int id);
        Task AddReturnRequestAsync(ReturnRequest returnRequest);
        Task UpdateReturnRequestAsync(ReturnRequest returnRequest);
        Task DeleteReturnRequestAsync(int id);
    }
}
