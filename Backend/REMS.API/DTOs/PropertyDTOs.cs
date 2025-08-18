using NetTopologySuite.Geometries;
using REMS.API.Models;

namespace REMS.API.DTOs
{
    public class PropertyCreateDto
    {
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string ParcelNumber { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public PropertyType PropertyType { get; set; }
        public Polygon Coordinates { get; set; } = null!;
    }

    public class PropertyUpdateDto
    {
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string ParcelNumber { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public PropertyType PropertyType { get; set; }
        public Polygon Coordinates { get; set; } = null!;
    }

    public class PropertyResponseDto
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string ParcelNumber { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public Polygon Coordinates { get; set; } = null!;
        public string? ImagePath { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class PropertyFilterDto
    {
        public string? City { get; set; }
        public string? District { get; set; }
        public string? Neighborhood { get; set; }
        public string? ParcelNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? Address { get; set; }
        public string? PropertyType { get; set; }
        public int? UserId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
