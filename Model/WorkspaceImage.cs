using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class WorkspaceImage : BaseEntity
    {
        
        public int WorkspaceId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(max)")]
        public string ImageUrl { get; set; }

        [MaxLength(255)]
        public string Caption { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual WorkSpaces Workspace { get; set; }
    }
}
