using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class PopularItemsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {            var model = new PopularItemsViewModel
            {
                Items = new List<PopularItem>
                {
                    new PopularItem
                    {
                        Id = 1,
                        Name = "Oda Kokusu",
                        ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/eb10fe3a-0428-4a05-a31e-e4210efa1c1a.jpeg",
                        ShopUrl = "/oda-kokusu",
                        AosDelay = "100"
                    },
                    new PopularItem
                    {
                        Id = 2,
                        Name = "Masa Örtüsü",
                        ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/1e080495-1fc0-4552-8f9a-e4aed6d19a6f.jpeg",
                        ShopUrl = "/masa-ortusu",
                        AosDelay = "200"
                    },
                    new PopularItem
                    {
                        Id = 3,
                        Name = "Dekoratif Mum",
                        ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/10569309-c15d-4d8f-833b-5e0090b759f5.jpeg",
                        ShopUrl = "/dekoratif-mum",
                        AosDelay = "300"
                    },
                    new PopularItem
                    {
                        Id = 4,
                        Name = "Þeffaf Koruyucu",
                        ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/9b041b24-ec6e-4887-bfce-b1804cf6b2e5.jpeg",
                        ShopUrl = "/masa-ortusu",
                        AosDelay = "400"
                    }
                }
            };

            return View(model);
        }
    }
}
