using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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
        }        public async Task<ServiceResult<IEnumerable<AddressDto>>> GetUserAddressesAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ServiceResult<IEnumerable<AddressDto>>.FailResult("Kullanıcı bulunamadı.");
                }

                var addresses = await _addressRepository.GetAllAsync();
                var userAddresses = addresses.Where(a => a.UserId == userId);                var addressDtos = userAddresses.Select(a => new AddressDto
                {
                    Id = a.Id,
                    Title = a.Title ?? string.Empty,
                    City = a.City ?? string.Empty,
                    District = a.District ?? string.Empty,
                    Street = a.Street ?? string.Empty,
                    ZipCode = a.ZipCode,
                    PhoneNumber = a.PhoneNumber,
                    ReceiverName = a.ReceiverName ?? string.Empty,
                    IsDefault = a.IsDefault,
                    UserId = a.UserId,
                    // JavaScript ile uyumlu özellikler
                    RecipientName = a.ReceiverName ?? string.Empty,
                    FullAddress = $"{a.Street ?? ""}, {a.District ?? ""}, {a.City ?? ""}".Trim(' ', ','),
                    PostalCode = a.ZipCode ?? string.Empty
                });

                return ServiceResult<IEnumerable<AddressDto>>.SuccessResult("Adresler başarıyla getirildi.", addressDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı adresleri getirilirken hata oluştu");
                return ServiceResult<IEnumerable<AddressDto>>.FailResult("Adresler getirilirken bir hata oluştu.");
            }
        }        public async Task<ServiceResult<AddressDto>> GetAddressByIdAsync(int id)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null)
                {
                    return ServiceResult<AddressDto>.FailResult("Adres bulunamadı.");
                }                var addressDto = new AddressDto
                {
                    Id = address.Id,
                    Title = address.Title ?? string.Empty,
                    City = address.City ?? string.Empty,
                    District = address.District ?? string.Empty,
                    Street = address.Street ?? string.Empty,
                    ZipCode = address.ZipCode,
                    PhoneNumber = address.PhoneNumber,
                    ReceiverName = address.ReceiverName ?? string.Empty,
                    IsDefault = address.IsDefault,
                    UserId = address.UserId,
                    // JavaScript ile uyumlu özellikler
                    RecipientName = address.ReceiverName ?? string.Empty,
                    FullAddress = $"{address.Street ?? ""}, {address.District ?? ""}, {address.City ?? ""}".Trim(' ', ','),
                    PostalCode = address.ZipCode ?? string.Empty
                };

                return ServiceResult<AddressDto>.SuccessResult("Adres başarıyla getirildi.", addressDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adres getirilirken hata oluştu");
                return ServiceResult<AddressDto>.FailResult("Adres getirilirken bir hata oluştu.");
            }
        }

        public async Task<ServiceResult<AddressDto>> AddAddressAsync(string userId, CreateAddressDto createAddressDto)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ServiceResult<AddressDto>.FailResult("Kullanıcı bulunamadı.");
                }

                // Eğer bu adres varsayılan olarak işaretlendiyse, diğer adresleri varsayılan olmaktan çıkar
                if (createAddressDto.IsDefault)
                {
                    var userAddresses = await _addressRepository.GetAllAsync();
                    var currentDefaultAddresses = userAddresses.Where(a => a.UserId == userId && a.IsDefault);
                    foreach (var defaultAddress in currentDefaultAddresses)
                    {
                        defaultAddress.IsDefault = false;
                        _addressRepository.Update(defaultAddress);
                    }
                }                var address = new Address
                {
                    Title = createAddressDto.Title,
                    City = createAddressDto.City,
                    District = createAddressDto.District,
                    Street = createAddressDto.Street,
                    ZipCode = createAddressDto.ZipCode,
                    PhoneNumber = createAddressDto.PhoneNumber,
                    ReceiverName = createAddressDto.ReceiverName,
                    IsDefault = createAddressDto.IsDefault,
                    UserId = userId
                };                _addressRepository.Add(address);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);                var addressDto = new AddressDto
                {
                    Id = address.Id,
                    Title = address.Title ?? string.Empty,
                    City = address.City ?? string.Empty,
                    District = address.District ?? string.Empty,
                    Street = address.Street ?? string.Empty,
                    ZipCode = address.ZipCode,
                    PhoneNumber = address.PhoneNumber,
                    ReceiverName = address.ReceiverName ?? string.Empty,
                    IsDefault = address.IsDefault,
                    UserId = address.UserId,
                    // JavaScript ile uyumlu özellikler
                    RecipientName = address.ReceiverName ?? string.Empty,
                    FullAddress = $"{address.Street ?? ""}, {address.District ?? ""}, {address.City ?? ""}".Trim(' ', ','),
                    PostalCode = address.ZipCode ?? string.Empty
                };

                return ServiceResult<AddressDto>.SuccessResult("Adres başarıyla eklendi.", addressDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adres eklenirken hata oluştu");
                return ServiceResult<AddressDto>.FailResult("Adres eklenirken bir hata oluştu.");
            }
        }

        public async Task<ServiceResult<AddressDto>> UpdateAddressAsync(int id, string userId, CreateAddressDto updateAddressDto)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null)
                {
                    return ServiceResult<AddressDto>.FailResult("Adres bulunamadı.");
                }

                if (address.UserId != userId)
                {
                    return ServiceResult<AddressDto>.FailResult("Bu adresi güncelleme yetkiniz yok.");
                }

                // Eğer bu adres varsayılan olarak işaretlendiyse, diğer adresleri varsayılan olmaktan çıkar
                if (updateAddressDto.IsDefault && !address.IsDefault)
                {
                    var userAddresses = await _addressRepository.GetAllAsync();
                    var currentDefaultAddresses = userAddresses.Where(a => a.UserId == userId && a.IsDefault);
                    foreach (var defaultAddress in currentDefaultAddresses)
                    {
                        defaultAddress.IsDefault = false;
                        _addressRepository.Update(defaultAddress);
                    }
                }                address.Title = updateAddressDto.Title;
                address.City = updateAddressDto.City;
                address.District = updateAddressDto.District;
                address.Street = updateAddressDto.Street;
                address.ZipCode = updateAddressDto.ZipCode;
                address.PhoneNumber = updateAddressDto.PhoneNumber;
                address.ReceiverName = updateAddressDto.ReceiverName;
                address.IsDefault = updateAddressDto.IsDefault;                _addressRepository.Update(address);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);                var addressDto = new AddressDto
                {
                    Id = address.Id,
                    Title = address.Title ?? string.Empty,
                    City = address.City ?? string.Empty,
                    District = address.District ?? string.Empty,
                    Street = address.Street ?? string.Empty,
                    ZipCode = address.ZipCode,
                    PhoneNumber = address.PhoneNumber,
                    ReceiverName = address.ReceiverName ?? string.Empty,
                    IsDefault = address.IsDefault,
                    UserId = address.UserId,
                    // JavaScript ile uyumlu özellikler
                    RecipientName = address.ReceiverName ?? string.Empty,
                    FullAddress = $"{address.Street ?? ""}, {address.District ?? ""}, {address.City ?? ""}".Trim(' ', ','),
                    PostalCode = address.ZipCode ?? string.Empty
                };

                return ServiceResult<AddressDto>.SuccessResult("Adres başarıyla güncellendi.", addressDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adres güncellenirken hata oluştu");
                return ServiceResult<AddressDto>.FailResult("Adres güncellenirken bir hata oluştu.");
            }
        }

        public async Task<ServiceResult> DeleteAddressAsync(int id, string userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null)
                {
                    return ServiceResult.FailResult("Adres bulunamadı.");
                }

                if (address.UserId != userId)
                {
                    return ServiceResult.FailResult("Bu adresi silme yetkiniz yok.");
                }

                _addressRepository.Delete(id);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return ServiceResult.SuccessResult("Adres başarıyla silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adres silinirken hata oluştu");
                return ServiceResult.FailResult("Adres silinirken bir hata oluştu.");
            }
        }

        public async Task<ServiceResult> SetDefaultAddressAsync(int id, string userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null)
                {
                    return ServiceResult.FailResult("Adres bulunamadı.");
                }

                if (address.UserId != userId)
                {
                    return ServiceResult.FailResult("Bu adresi varsayılan yapma yetkiniz yok.");
                }

                // Diğer adresleri varsayılan olmaktan çıkar
                var userAddresses = await _addressRepository.GetAllAsync();
                var currentDefaultAddresses = userAddresses.Where(a => a.UserId == userId && a.IsDefault);
                foreach (var defaultAddress in currentDefaultAddresses)
                {
                    defaultAddress.IsDefault = false;
                    _addressRepository.Update(defaultAddress);
                }

                // Bu adresi varsayılan yap
                address.IsDefault = true;
                _addressRepository.Update(address);

                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return ServiceResult.SuccessResult("Varsayılan adres başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Varsayılan adres ayarlanırken hata oluştu");
                return ServiceResult.FailResult("Varsayılan adres ayarlanırken bir hata oluştu.");
            }
        }
    }
}

