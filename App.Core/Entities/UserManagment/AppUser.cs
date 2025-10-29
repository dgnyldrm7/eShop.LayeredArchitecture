using App.Core.Entities.OrderManagment;
using App.Core.Entities.ProductManagment;
using App.Core.Entities.PromotionManagment;
using Microsoft.AspNetCore.Identity;

namespace App.Core.Entities.UserManagment
{    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime? BirthDate { get; set; }    
        public string? Gender { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? PostalCode { get; set; }
        
        // Navigation Properties
        public List<Question>? Questions { get; set; }
        public List<Rating>? Ratings { get; set; }
        public List<Address>? Addresses { get; set; }
        public List<Order>? Orders { get; set; }
        public List<Cart>? Carts { get; set; }
        public List<Comment>? Comments { get; set; }
        public List<Favorite>? Favorites { get; set; }
        public List<UserCoupon>? UserCoupons { get; set;}
    }
}