using Microsoft.AspNetCore.Mvc;
using App.RazorPages.Viewmodels;

namespace App.RazorPages.ViewComponents;

public class HotDealProductsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var model = new ProductListViewModel
        {
            SectionTitle = "Hot Deal Products",
            Products = GenerateSampleProducts()
        };

        return View(model);
    }

    private List<ProductViewModel> GenerateSampleProducts()
    {
        return new List<ProductViewModel>
        {
            new ProductViewModel
            {
                Id = 1,
                Name = "Modern Minimalist Chair",
                ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 299.99m,
                OldPrice = 399.99m,
                IsNew = false,
                IsOnSale = true,
                IsOutOfStock = false,
                Rating = 5,
                ProductUrl = "/products/modern-minimalist-chair"
            },
            new ProductViewModel
            {
                Id = 2,
                Name = "Scandinavian Dining Table",
                ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 899.00m,
                OldPrice = null,
                IsNew = true,
                IsOnSale = false,
                IsOutOfStock = false,
                Rating = 4,
                ProductUrl = "/products/scandinavian-dining-table"
            },
            new ProductViewModel
            {
                Id = 3,
                Name = "Luxury Velvet Sofa",
                ImageUrl = "https://images.unsplash.com/photo-1567538096630-e0c55bd6374c?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 1299.00m,
                OldPrice = 1599.00m,
                IsNew = false,
                IsOnSale = true,
                IsOutOfStock = false,
                Rating = 5,
                ProductUrl = "/products/luxury-velvet-sofa"
            },
            new ProductViewModel
            {
                Id = 4,
                Name = "Industrial Coffee Table",
                ImageUrl = "https://images.unsplash.com/photo-1549497538-303791108f95?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 459.99m,
                OldPrice = null,
                IsNew = false,
                IsOnSale = false,
                IsOutOfStock = true,
                Rating = 4,
                ProductUrl = "/products/industrial-coffee-table"
            },
            new ProductViewModel
            {
                Id = 5,
                Name = "Contemporary Bookshelf",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 399.00m,
                OldPrice = 499.00m,
                IsNew = true,
                IsOnSale = true,
                IsOutOfStock = false,
                Rating = 4,
                ProductUrl = "/products/contemporary-bookshelf"
            },
            new ProductViewModel
            {
                Id = 6,
                Name = "Ergonomic Office Chair",
                ImageUrl = "https://images.unsplash.com/photo-1541558869434-2840d308329a?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 549.99m,
                OldPrice = null,
                IsNew = true,
                IsOnSale = false,
                IsOutOfStock = false,
                Rating = 5,
                ProductUrl = "/products/ergonomic-office-chair"
            },
            new ProductViewModel
            {
                Id = 7,
                Name = "Marble Side Table",
                ImageUrl = "https://images.unsplash.com/photo-1506439773649-6e0eb8cfb237?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 229.00m,
                OldPrice = 299.00m,
                IsNew = false,
                IsOnSale = true,
                IsOutOfStock = true,
                Rating = 3,
                ProductUrl = "/products/marble-side-table"
            },
            new ProductViewModel
            {
                Id = 8,
                Name = "Designer Floor Lamp",
                ImageUrl = "https://images.unsplash.com/photo-1524484485831-a92ffc0de03f?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                Price = 189.99m,
                OldPrice = null,
                IsNew = false,
                IsOnSale = false,
                IsOutOfStock = false,
                Rating = 4,
                ProductUrl = "/products/designer-floor-lamp"
            }
        };
    }
}