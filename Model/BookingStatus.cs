using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class BookingStatus : BaseEntity
    {
        

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } // Pending, Confirmed, Cancelled, Completed, etc.

        [MaxLength(255)]
        public string Description { get; set; }

        // Navigation properties
        public virtual List<Booking> Bookings { get; set; }
    }
}
