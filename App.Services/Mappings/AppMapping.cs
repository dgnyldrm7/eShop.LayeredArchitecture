using AutoMapper;
using App.Core.DTOs.ContentManagement;
using App.Core.Entities.ContentManagement;

namespace App.Services.Mappings
{
    public class AppMapping : Profile
    {
        public AppMapping()
        {
            // Hero Slider Mappings
            CreateMap<HeroSlider, HeroSliderDto>();
            CreateMap<CreateHeroSliderDto, HeroSlider>();
            CreateMap<UpdateHeroSliderDto, HeroSlider>();
        }
    }
}