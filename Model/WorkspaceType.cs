using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class WorkspaceType : BaseEntity
    {
        

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Private Office, Meeting Room, Hot Desk, etc.

        [MaxLength(500)]
        public string Description { get; set; }

        // Navigation properties
        public virtual List<WorkSpaces> Workspaces { get; set; }
    }
}
