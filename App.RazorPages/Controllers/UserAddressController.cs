using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // adres işlemleri için login zorunlu
    public class UserAddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public UserAddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        // ============================================================
        //  HELPER → Login kullanıcı ID al
        // ============================================================
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // ============================================================
        //  GET: api/UserAddress
        //  Kullanıcının adres listesini getir
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetUserAddresses()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Kullanıcı oturumu bulunamadı."));

            var result = await _addressService.GetUserAddressesAsync(userId);
            return Ok(result);
        }

        // ============================================================
        //  GET: api/UserAddress/{id}
        //  Tek adres getir
        // ============================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById(int id)
        {
            var result = await _addressService.GetAddressByIdAsync(id);
            return Ok(result);
        }

        // ============================================================
        //  POST: api/UserAddress
        //  Adres ekle
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> AddAddress([FromBody] CreateAddressDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Kullanıcı oturumu bulunamadı."));

            var result = await _addressService.AddAddressAsync(userId, dto);
            return Ok(result);
        }

        // ============================================================
        //  PUT: api/UserAddress/{id}
        //  Adres güncelle
        // ============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] CreateAddressDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Kullanıcı oturumu bulunamadı."));

            var result = await _addressService.UpdateAddressAsync(id, userId, dto);
            return Ok(result);
        }

        // ============================================================
        //  DELETE: api/UserAddress/{id}
        //  Adres sil
        // ============================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Kullanıcı oturumu bulunamadı."));

            var result = await _addressService.DeleteAddressAsync(id, userId);
            return Ok(result);
        }

        // ============================================================
        //  PUT: api/UserAddress/{id}/default
        //  Varsayılan adres yap
        // ============================================================
        [HttpPut("{id}/default")]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Kullanıcı oturumu bulunamadı."));

            var result = await _addressService.SetDefaultAddressAsync(id, userId);
            return Ok(result);
        }
    }
}
