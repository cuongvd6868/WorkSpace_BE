using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class PromotionUsage : BaseEntity
    {
        
        public int PromotionId { get; set; }
        public int BookingId { get; set; }
        public string UserId { get; set; }

        public decimal DiscountAmount { get; set; }

        public DateTime UsedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Promotion Promotion { get; set; }
        public virtual Booking Booking { get; set; }
        public virtual AppUser User { get; set; }
    }
}
