using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class AvailabilitySchedule : BaseEntity
    {
        
        public int WorkspaceId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Navigation properties
        public virtual WorkSpaces Workspace { get; set; }
    }
}
