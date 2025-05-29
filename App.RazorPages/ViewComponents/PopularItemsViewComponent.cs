using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class PopularItemsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var model = new PopularItemsViewModel
            {
                Items = new List<PopularItem>
                {                    new PopularItem
                    {
                        Id = 1,
                        Name = "Glasses",
                        ImageUrl = "https://images.unsplash.com/photo-1511499767150-a48a237f0083?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=1000&q=80",
                        ShopUrl = "/shop",
                        AosDelay = "100"
                    },
                    new PopularItem
                    {
                        Id = 2,
                        Name = "Watches",
                        ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=1000&q=80",
                        ShopUrl = "/shop",
                        AosDelay = "200"
                    },
                    new PopularItem
                    {
                        Id = 3,
                        Name = "Jackets",
                        ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=1000&q=80",
                        ShopUrl = "/shop",
                        AosDelay = "8000"
                    },
                    new PopularItem
                    {
                        Id = 4,
                        Name = "Clothes",
                        ImageUrl = "https://images.unsplash.com/photo-1445205170230-053b83016050?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=1000&q=80",
                        ShopUrl = "/shop",
                        AosDelay = "400"
                    }
                }
            };

            return View(model);
        }
    }
}
