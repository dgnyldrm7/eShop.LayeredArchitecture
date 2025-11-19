using App.Core.DTOs.User;
using App.Core.Result;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface ISubscriberService
    {
        Task<ServiceResult> AddSubscribeAsync(SubscriberDto subscriberdto);
        Task<ServiceResult> RemoveSubscriberAsync(int subscriberId);

        Task<ServiceResult> GetAllSubscribersAsync();
    }
}
