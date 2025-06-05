using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;

namespace App.Services.Services.ContentManagement
{
    public class PopularItemService : IPopularItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPopularItemRepository _popularItemRepository;

        public PopularItemService(IUnitOfWork unitOfWork, IPopularItemRepository popularItemRepository)
        {
            _unitOfWork = unitOfWork;
            _popularItemRepository = popularItemRepository;
        }        public async Task<ServiceResult<List<PopularItem>>> GetActivePopularItemsAsync()
        {
            try
            {
                var popularItems = await _popularItemRepository.GetActivePopularItemsAsync();
                return ServiceResult<List<PopularItem>>.SuccessResult("Popüler öğeler başarıyla getirildi", popularItems);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<PopularItem>>.FailResult($"Popüler öğeler getirilirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<PopularItem>>> GetAllPopularItemsAsync()
        {
            try
            {
                var popularItems = await _popularItemRepository.GetPopularItemsByDisplayOrderAsync();
                return ServiceResult<List<PopularItem>>.SuccessResult("Popüler öğeler başarıyla getirildi", popularItems);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<PopularItem>>.FailResult($"Popüler öğeler getirilirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<PopularItem>> GetPopularItemByIdAsync(int id)
        {
            try
            {
                var popularItem = await _popularItemRepository.GetByIdAsync(id);
                if (popularItem == null)
                {
                    return ServiceResult<PopularItem>.FailResult("Popüler öğe bulunamadı");
                }

                return ServiceResult<PopularItem>.SuccessResult("Popüler öğe başarıyla getirildi", popularItem);
            }
            catch (Exception ex)
            {
                return ServiceResult<PopularItem>.FailResult($"Popüler öğe getirilirken hata oluştu: {ex.Message}");
            }
        }        public async Task<ServiceResult<PopularItem>> CreatePopularItemAsync(PopularItem popularItem)
        {
            try
            {
                popularItem.CreatedAt = DateTime.Now;
                popularItem.IsActive = true;

                await _popularItemRepository.AddAsync(popularItem);
                await _unitOfWork.CommitAsync();

                return ServiceResult<PopularItem>.SuccessResult("Popüler öğe başarıyla oluşturuldu", popularItem);
            }
            catch (Exception ex)
            {
                return ServiceResult<PopularItem>.FailResult($"Popüler öğe oluşturulurken hata oluştu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<PopularItem>> UpdatePopularItemAsync(PopularItem popularItem)
        {
            try
            {
                var existingItem = await _popularItemRepository.GetByIdAsync(popularItem.Id);
                if (existingItem == null)
                {
                    return ServiceResult<PopularItem>.FailResult("Güncellenecek popüler öğe bulunamadı");
                }

                existingItem.Name = popularItem.Name;
                existingItem.ImageUrl = popularItem.ImageUrl;
                existingItem.ShopUrl = popularItem.ShopUrl;
                existingItem.AosDelay = popularItem.AosDelay;
                existingItem.DisplayOrder = popularItem.DisplayOrder;
                existingItem.IsActive = popularItem.IsActive;

                await _popularItemRepository.UpdateAsync(existingItem);
                await _unitOfWork.CommitAsync();

                return ServiceResult<PopularItem>.SuccessResult("Popüler öğe başarıyla güncellendi", existingItem);
            }
            catch (Exception ex)
            {
                return ServiceResult<PopularItem>.FailResult($"Popüler öğe güncellenirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeletePopularItemAsync(int id)
        {
            try
            {
                var popularItem = await _popularItemRepository.GetByIdAsync(id);
                if (popularItem == null)
                {
                    return ServiceResult<bool>.FailResult("Silinecek popüler öğe bulunamadı");
                }

                await _popularItemRepository.DeleteAsync(popularItem);
                await _unitOfWork.CommitAsync();

                return ServiceResult<bool>.SuccessResult("Popüler öğe başarıyla silindi", true);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.FailResult($"Popüler öğe silinirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> TogglePopularItemStatusAsync(int id)
        {
            try
            {
                var popularItem = await _popularItemRepository.GetByIdAsync(id);
                if (popularItem == null)
                {
                    return ServiceResult<bool>.FailResult("Popüler öğe bulunamadı");
                }

                popularItem.IsActive = !popularItem.IsActive;

                await _popularItemRepository.UpdateAsync(popularItem);
                await _unitOfWork.CommitAsync();

                string message = popularItem.IsActive ? "Popüler öğe aktif edildi" : "Popüler öğe pasif edildi";
                return ServiceResult<bool>.SuccessResult(message, true);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.FailResult($"Popüler öğe durumu değiştirilirken hata oluştu: {ex.Message}");
            }
        }
    }
}
