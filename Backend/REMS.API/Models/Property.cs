using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace REMS.API.Models
{
    public class Property
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Neighborhood { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ParcelNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LotNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public PropertyType PropertyType { get; set; }

        [Required]
        public Polygon Coordinates { get; set; } = null!;

        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Foreign key
        public int UserId { get; set; }

        // Navigation property
        public virtual User User { get; set; } = null!;
    }

    public enum PropertyType
    {
        Land = 0,
        Building = 1,
        Residence = 2
    }
}
