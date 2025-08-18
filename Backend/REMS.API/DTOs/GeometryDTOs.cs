using NetTopologySuite.Geometries;

namespace REMS.API.DTOs
{
    public class GeometryCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public Polygon Shape { get; set; } = null!;
    }

    public class GeometryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Polygon Shape { get; set; } = null!;
        public double Area { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AreaAnalysisDto
    {
        public string Operation { get; set; } = string.Empty;
        public Polygon? PolygonA { get; set; }
        public Polygon? PolygonB { get; set; }
        public Polygon? PolygonC { get; set; }
    }

    public class GeometryAnalysisResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public NetTopologySuite.Geometries.Geometry? ResultGeometry { get; set; }
        public double Area { get; set; }
        public string? SavedGeometryName { get; set; }
    }
}
