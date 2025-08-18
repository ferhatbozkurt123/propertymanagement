using NetTopologySuite.Geometries;

namespace REMS.API.Models
{
    public class Geometry
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Polygon Shape { get; set; } = null!;
        public double Area { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
