using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class AddressService : IAddressService
    {
        private readonly ILogger<AddressService> _logger;
        private readonly IGenericRepository<Address> _addressRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;

        public AddressService(
            IGenericRepository<Address> addressRepository,
            ILogger<AddressService> logger,
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager)
        {
            _addressRepository = addressRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IEnumerable<Address>> GetAllAddressesAsync()
        {
            return await _addressRepository.GetAllAsync();
        }

        public async Task<Address?> GetAddressByIdAsync(int id)
        {
            return await _addressRepository.GetByIdAsync(id);
        }

        public async Task AddAddressAsync(Address address)
        {
            if (string.IsNullOrEmpty(address.UserId))
                throw new ArgumentException("UserId zorunludur.");
            var user = await _userManager.FindByIdAsync(address.UserId);
            if (user == null)
                throw new ArgumentException($"UserId {address.UserId} ile bir kullanıcı bulunamadı.");
            _addressRepository.Add(address);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateAddressAsync(Address address)
        {
            if (string.IsNullOrEmpty(address.UserId))
                throw new ArgumentException("UserId zorunludur.");
            var user = await _userManager.FindByIdAsync(address.UserId);
            if (user == null)
                throw new ArgumentException($"UserId {address.UserId} ile bir kullanıcı bulunamadı.");
            _addressRepository.Update(address);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteAddressAsync(int id)
        {
            _addressRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
