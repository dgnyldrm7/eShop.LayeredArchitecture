using App.Core.Common.Entities;
using App.Core.Entities.OrderManagment;
using App.Core.Entities.UserManagment;
using App.Core.Enums;

namespace App.Core.Entities.ReturnManagment
{
    public class ReturnRequest : EntityBase<int>
    {
        public int OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; } = default!;

        public string UserId { get; set; } = default!;
        public AppUser? AppUser { get; set; }

        public ReturnStatus Status { get; set; } = ReturnStatus.Pending;

        public string Reason { get; set; } = string.Empty;
        public string? AdminNote { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedDate { get; set; }
    }
}