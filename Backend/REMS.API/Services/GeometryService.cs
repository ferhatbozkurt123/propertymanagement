using Microsoft.EntityFrameworkCore;
using REMS.API.Data;
using REMS.API.DTOs;
using REMS.API.Interfaces;
using REMS.API.Models;
using NetTopologySuite.Geometries;

namespace REMS.API.Services
{
    public class GeometryService : IGeometryService
    {
        private readonly REMSDbContext _context;

        public GeometryService(REMSDbContext context)
        {
            _context = context;
        }

        public async Task<GeometryResponseDto> SaveGeometryAsync(string name, Polygon shape, double area)
        {
            var geometry = new Models.Geometry
            {
                Name = name,
                Shape = shape,
                Area = area,
                CreatedAt = DateTime.UtcNow
            };

            _context.Geometries.Add(geometry);
            await _context.SaveChangesAsync();

            return new GeometryResponseDto
            {
                Id = geometry.Id,
                Name = geometry.Name,
                Shape = geometry.Shape,
                Area = geometry.Area,
                CreatedAt = geometry.CreatedAt
            };
        }

        public async Task<GeometryResponseDto> GetGeometryByNameAsync(string name)
        {
            var geometry = await _context.Geometries
                .FirstOrDefaultAsync(g => g.Name == name);

            if (geometry == null)
                return null;

            return new GeometryResponseDto
            {
                Id = geometry.Id,
                Name = geometry.Name,
                Shape = geometry.Shape,
                Area = geometry.Area,
                CreatedAt = geometry.CreatedAt
            };
        }

        public async Task<IEnumerable<GeometryResponseDto>> GetAllGeometriesAsync()
        {
            var geometries = await _context.Geometries
                .Select(g => new GeometryResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Shape = g.Shape,
                    Area = g.Area,
                    CreatedAt = g.CreatedAt
                })
                .ToListAsync();

            return geometries;
        }

        public async Task<GeometryAnalysisResultDto> ComputeIntersectionAsync(Polygon polygonA, Polygon polygonB)
        {
            try
            {
                var intersection = polygonA.Intersection(polygonB);

                if (intersection.IsEmpty || intersection.Area == 0)
                {
                    return new GeometryAnalysisResultDto
                    {
                        Success = false,
                        Message = "No intersection found.",
                        ResultGeometry = null,
                        Area = 0
                    };
                }

                var area = intersection.Area;

                return new GeometryAnalysisResultDto
                {
                    Success = true,
                    Message = $"Intersection computed successfully. Area: {area:F2} m²",
                    ResultGeometry = intersection,
                    Area = area
                };
            }
            catch (Exception ex)
            {
                return new GeometryAnalysisResultDto
                {
                    Success = false,
                    Message = $"Error computing intersection: {ex.Message}",
                    ResultGeometry = null,
                    Area = 0
                };
            }
        }

        public async Task<GeometryAnalysisResultDto> ComputeUnionAsync(Polygon polygonA, Polygon polygonB)
        {
            try
            {
                var union = polygonA.Union(polygonB);
                var area = union.Area;

                // Save the result as geometry D
                var geometryD = await SaveGeometryAsync("D", union as Polygon, area);

                return new GeometryAnalysisResultDto
                {
                    Success = true,
                    Message = $"Union computed successfully. Area: {area:F2} m²",
                    ResultGeometry = union,
                    Area = area,
                    SavedGeometryName = "D"
                };
            }
            catch (Exception ex)
            {
                return new GeometryAnalysisResultDto
                {
                    Success = false,
                    Message = $"Error computing union: {ex.Message}",
                    ResultGeometry = null,
                    Area = 0
                };
            }
        }

        public async Task<GeometryAnalysisResultDto> ComputeUnionOfThreeAsync(Polygon polygonA, Polygon polygonB, Polygon polygonC)
        {
            try
            {
                // First union A and B
                var unionAB = polygonA.Union(polygonB);
                
                // Then union with C
                var unionABC = unionAB.Union(polygonC);
                var area = unionABC.Area;

                // Save the result as geometry E
                var geometryE = await SaveGeometryAsync("E", unionABC as Polygon, area);

                return new GeometryAnalysisResultDto
                {
                    Success = true,
                    Message = $"Union of three polygons computed successfully. Area: {area:F2} m²",
                    ResultGeometry = unionABC,
                    Area = area,
                    SavedGeometryName = "E"
                };
            }
            catch (Exception ex)
            {
                return new GeometryAnalysisResultDto
                {
                    Success = false,
                    Message = $"Error computing union of three polygons: {ex.Message}",
                    ResultGeometry = null,
                    Area = 0
                };
            }
        }

        public async Task<bool> DeleteGeometryAsync(string name)
        {
            var geometry = await _context.Geometries
                .FirstOrDefaultAsync(g => g.Name == name);

            if (geometry == null)
                return false;

            _context.Geometries.Remove(geometry);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearAllGeometriesAsync()
        {
            var geometries = await _context.Geometries.ToListAsync();
            
            if (!geometries.Any())
                return true;

            _context.Geometries.RemoveRange(geometries);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
