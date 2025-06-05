using App.Core.DTOs.ContentManagement;
using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Core.Interfaces.Services.ContentManagement;
using App.Core.Result;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.ContentManagement;

public class HeroSliderService : IHeroSliderService
{
    private readonly IHeroSliderRepository _heroSliderRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<HeroSliderService> _logger;

    public HeroSliderService(
        IHeroSliderRepository heroSliderRepository,
        IMapper mapper,
        ILogger<HeroSliderService> logger)
    {
        _heroSliderRepository = heroSliderRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResult<IEnumerable<HeroSliderDto>>> GetAllAsync()
    {
        try
        {
            var heroSliders = await _heroSliderRepository.GetAllAsync();
            var orderedSliders = heroSliders.OrderBy(x => x.DisplayOrder).ToList();
            var sliderDtos = _mapper.Map<IEnumerable<HeroSliderDto>>(orderedSliders);
            
            return ServiceResult<IEnumerable<HeroSliderDto>>.SuccessResult("Hero sliders retrieved successfully", sliderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all hero sliders");
            return ServiceResult<IEnumerable<HeroSliderDto>>.FailResult("An error occurred while retrieving hero sliders");
        }
    }

    public async Task<ServiceResult<IEnumerable<HeroSliderDto>>> GetActiveAsync()
    {
        try
        {
            var activeSliders = await _heroSliderRepository.GetActiveAsync();
            var sliderDtos = _mapper.Map<IEnumerable<HeroSliderDto>>(activeSliders);
            
            return ServiceResult<IEnumerable<HeroSliderDto>>.SuccessResult("Active hero sliders retrieved successfully", sliderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting active hero sliders");
            return ServiceResult<IEnumerable<HeroSliderDto>>.FailResult("An error occurred while retrieving active hero sliders");
        }
    }

    public async Task<ServiceResult<HeroSliderDto>> GetByIdAsync(int id)
    {
        try
        {
            var heroSlider = await _heroSliderRepository.GetByIdAsync(id);
            if (heroSlider == null)
            {
                return ServiceResult<HeroSliderDto>.FailResult("Hero slider not found");
            }

            var sliderDto = _mapper.Map<HeroSliderDto>(heroSlider);
            return ServiceResult<HeroSliderDto>.SuccessResult("Hero slider retrieved successfully", sliderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting hero slider by id: {Id}", id);
            return ServiceResult<HeroSliderDto>.FailResult("An error occurred while retrieving hero slider");
        }
    }

    public async Task<ServiceResult<HeroSliderDto>> CreateAsync(CreateHeroSliderDto createDto)
    {
        try
        {
            var heroSlider = _mapper.Map<HeroSlider>(createDto);
            var createdSlider = await _heroSliderRepository.AddAsync(heroSlider);
            var sliderDto = _mapper.Map<HeroSliderDto>(createdSlider);

            return ServiceResult<HeroSliderDto>.SuccessResult("Hero slider created successfully", sliderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating hero slider");
            return ServiceResult<HeroSliderDto>.FailResult("An error occurred while creating hero slider");
        }
    }

    public async Task<ServiceResult<HeroSliderDto>> UpdateAsync(UpdateHeroSliderDto updateDto)
    {
        try
        {
            var existingSlider = await _heroSliderRepository.GetByIdAsync(updateDto.Id);
            if (existingSlider == null)
            {
                return ServiceResult<HeroSliderDto>.FailResult("Hero slider not found");
            }

            _mapper.Map(updateDto, existingSlider);
            var updatedSlider = await _heroSliderRepository.UpdateAsync(existingSlider);
            var sliderDto = _mapper.Map<HeroSliderDto>(updatedSlider);

            return ServiceResult<HeroSliderDto>.SuccessResult("Hero slider updated successfully", sliderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating hero slider with id: {Id}", updateDto.Id);
            return ServiceResult<HeroSliderDto>.FailResult("An error occurred while updating hero slider");
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        try
        {
            var exists = await _heroSliderRepository.ExistsAsync(id);
            if (!exists)
            {
                return ServiceResult<bool>.FailResult("Hero slider not found");
            }

            await _heroSliderRepository.DeleteAsync(id);
            return ServiceResult<bool>.SuccessResult("Hero slider deleted successfully", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting hero slider with id: {Id}", id);
            return ServiceResult<bool>.FailResult("An error occurred while deleting hero slider");
        }
    }

    public async Task<ServiceResult<bool>> ToggleActiveStatusAsync(int id)
    {
        try
        {
            var heroSlider = await _heroSliderRepository.GetByIdAsync(id);
            if (heroSlider == null)
            {
                return ServiceResult<bool>.FailResult("Hero slider not found");
            }

            heroSlider.IsActive = !heroSlider.IsActive;
            await _heroSliderRepository.UpdateAsync(heroSlider);
            
            return ServiceResult<bool>.SuccessResult("Hero slider status updated successfully", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while toggling active status for hero slider with id: {Id}", id);
            return ServiceResult<bool>.FailResult("An error occurred while updating hero slider status");
        }
    }

    public async Task<ServiceResult<bool>> UpdateDisplayOrderAsync(int id, int newOrder)
    {
        try
        {
            var heroSlider = await _heroSliderRepository.GetByIdAsync(id);
            if (heroSlider == null)
            {
                return ServiceResult<bool>.FailResult("Hero slider not found");
            }

            heroSlider.DisplayOrder = newOrder;
            await _heroSliderRepository.UpdateAsync(heroSlider);
            
            return ServiceResult<bool>.SuccessResult("Display order updated successfully", true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating display order for hero slider with id: {Id}", id);
            return ServiceResult<bool>.FailResult("An error occurred while updating display order");
        }
    }
}
