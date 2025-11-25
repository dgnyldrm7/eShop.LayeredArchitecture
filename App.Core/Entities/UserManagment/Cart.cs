using App.Core.Common.Entities;

namespace App.Core.Entities.UserManagment
{
    public class Cart : EntityBase<int>
    {
        public string? UserId { get; set; } //Login olan kullanıcılar için
        public string? CartSessionId { get; set; } //Login olmayan kullanıcılar için

        public List<CartItem>? CartItems { get; set; }
        public AppUser? AppUser { get; set; }
    }
}