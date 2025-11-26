using App.Core.DTOs.User;

namespace App.RazorPages.ViewModels
{
    public class NavbarViewModel
    {
        public int FavoriteCount { get; set; }
        public int BasketItemCount { get; set; }

        public CartSummaryDto? CartSummary { get; set; }
    }
}