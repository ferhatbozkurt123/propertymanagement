using REMS.API.DTOs;
using NetTopologySuite.Geometries;

namespace REMS.API.Interfaces
{
    public interface IGeometryService
    {
        Task<GeometryResponseDto> SaveGeometryAsync(string name, Polygon shape, double area);
        Task<GeometryResponseDto> GetGeometryByNameAsync(string name);
        Task<IEnumerable<GeometryResponseDto>> GetAllGeometriesAsync();
        Task<GeometryAnalysisResultDto> ComputeIntersectionAsync(Polygon polygonA, Polygon polygonB);
        Task<GeometryAnalysisResultDto> ComputeUnionAsync(Polygon polygonA, Polygon polygonB);
        Task<GeometryAnalysisResultDto> ComputeUnionOfThreeAsync(Polygon polygonA, Polygon polygonB, Polygon polygonC);
        Task<bool> DeleteGeometryAsync(string name);
        Task<bool> ClearAllGeometriesAsync();
    }
}
