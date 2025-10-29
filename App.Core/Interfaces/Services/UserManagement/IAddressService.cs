using App.Core.DTOs.User;
using App.Core.Result;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface IAddressService
    {
        Task<ServiceResult<IEnumerable<AddressDto>>> GetUserAddressesAsync(string userId);
        Task<ServiceResult<AddressDto>> GetAddressByIdAsync(int id);
        Task<ServiceResult<AddressDto>> AddAddressAsync(string userId, CreateAddressDto createAddressDto);
        Task<ServiceResult<AddressDto>> UpdateAddressAsync(int id, string userId, CreateAddressDto updateAddressDto);
        Task<ServiceResult> DeleteAddressAsync(int id, string userId);
        Task<ServiceResult> SetDefaultAddressAsync(int id, string userId);
    }
}
