using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Persistance.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Persistance.Repositories;

public class HeroSliderRepository : IHeroSliderRepository
{
    private readonly AppDbContext _context;
    private readonly DbSet<HeroSlider> _dbSet;

    public HeroSliderRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<HeroSlider>();
    }

    public async Task<HeroSlider?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public Task<IQueryable<HeroSlider>> GetQueryable()
    {
        return Task.FromResult(_dbSet.AsQueryable());
    }

    public async Task<IEnumerable<HeroSlider>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<IEnumerable<HeroSlider>> GetActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && 
                       (!x.StartDate.HasValue || x.StartDate <= DateTime.UtcNow) &&
                       (!x.EndDate.HasValue || x.EndDate >= DateTime.UtcNow))
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<HeroSlider> AddAsync(HeroSlider entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        var result = await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<HeroSlider> UpdateAsync(HeroSlider entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await UpdateAsync(entity);
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _dbSet.AnyAsync(x => x.Id == id);
    }
}
