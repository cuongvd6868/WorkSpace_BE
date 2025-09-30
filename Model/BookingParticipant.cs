using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class BookingParticipant : BaseEntity
    {
        
        public int BookingId { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        // Navigation properties
        public virtual Booking Booking { get; set; }
    }
}
