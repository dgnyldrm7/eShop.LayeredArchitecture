using App.Core.Entities.ContentManagement;

namespace App.Core.Interfaces.Repositories;

public interface IHeroSliderRepository
{
    Task<HeroSlider?> GetByIdAsync(int id);
    Task<IQueryable<HeroSlider>> GetQueryable();
    Task<IEnumerable<HeroSlider>> GetAllAsync();
    Task<IEnumerable<HeroSlider>> GetActiveAsync();
    Task<HeroSlider> AddAsync(HeroSlider entity);
    Task<HeroSlider> UpdateAsync(HeroSlider entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
