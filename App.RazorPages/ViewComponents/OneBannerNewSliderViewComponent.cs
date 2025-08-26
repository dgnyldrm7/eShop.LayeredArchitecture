using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class OneBannerNewSliderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Slider verilerinizi burada hazırlayabilirsiniz
            var sliderItems = new List<SliderItem>
            {
                new SliderItem
                {
                    Title = "Kore Cilt Bakımı",
                    Url = "/kore-cilt-bakimi",
                    MobileImageUrl = "https://cdn.myikas.com/images/theme-images/824d9571-66ea-434a-ab40-ac9f2a744a9b/image_10.webp",
                    DesktopImageUrl = "https://cdn.myikas.com/images/theme-images/d80a8f10-f8ba-491b-b1d8-0e6e7c418d20/image_3840.webp",
                    ContentTitle = "",
                    ContentSubtitle = ""
                }
                // Daha fazla slider item ekleyebilirsiniz
            };

            return View(sliderItems);
        }
    }

    public class SliderItem
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string MobileImageUrl { get; set; }
        public string DesktopImageUrl { get; set; }
        public string ContentTitle { get; set; }
        public string ContentSubtitle { get; set; }
    }
}
