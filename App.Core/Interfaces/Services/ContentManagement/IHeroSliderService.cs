using App.Core.DTOs.ContentManagement;
using App.Core.Result;

namespace App.Core.Interfaces.Services.ContentManagement;

public interface IHeroSliderService
{
    Task<ServiceResult<IEnumerable<HeroSliderDto>>> GetAllAsync();
    Task<ServiceResult<IEnumerable<HeroSliderDto>>> GetActiveAsync();
    Task<ServiceResult<HeroSliderDto>> GetByIdAsync(int id);
    Task<ServiceResult<HeroSliderDto>> CreateAsync(CreateHeroSliderDto createDto);
    Task<ServiceResult<HeroSliderDto>> UpdateAsync(UpdateHeroSliderDto updateDto);
    Task<ServiceResult<bool>> DeleteAsync(int id);
    Task<ServiceResult<bool>> ToggleActiveStatusAsync(int id);
    Task<ServiceResult<bool>> UpdateDisplayOrderAsync(int id, int newOrder);
}
