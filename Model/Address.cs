using System.ComponentModel.DataAnnotations;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Model
{
    public class Address : BaseEntity
    {
        [Required]
        [MaxLength(255)]
        public string Street { get; set; }

        [MaxLength(100)]
        public string City { get; set; }

        [MaxLength(100)]
        public string State { get; set; }

        [MaxLength(20)]
        public string PostalCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string Country { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Navigation properties
        public virtual List<WorkSpaces> Workspaces { get; set; }
    }
}
