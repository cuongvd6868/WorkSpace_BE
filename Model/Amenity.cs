using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class Amenity : BaseEntity
    {
        

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // WiFi, Projector, Coffee, etc.

        [MaxLength(255)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string IconClass { get; set; } // For UI

        // Navigation properties
        public virtual List<WorkspaceAmenity> WorkspaceAmenities { get; set; }
    }
}
