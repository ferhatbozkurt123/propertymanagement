using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REMS.API.DTOs;
using REMS.API.Interfaces;
using NetTopologySuite.Geometries;

namespace REMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GeometryController : ControllerBase
    {
        private readonly IGeometryService _geometryService;

        public GeometryController(IGeometryService geometryService)
        {
            _geometryService = geometryService;
        }

        [HttpPost("save")]
        public async Task<ActionResult<GeometryResponseDto>> SaveGeometry([FromBody] GeometryCreateDto createDto)
        {
            try
            {
                var result = await _geometryService.SaveGeometryAsync(createDto.Name, createDto.Shape, createDto.Shape.Area);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("name/{name}")]
        public async Task<ActionResult<GeometryResponseDto>> GetGeometryByName(string name)
        {
            try
            {
                var result = await _geometryService.GetGeometryByNameAsync(name);
                if (result == null)
                    return NotFound(new { message = "Geometry not found." });
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<GeometryResponseDto>>> GetAllGeometries()
        {
            try
            {
                var result = await _geometryService.GetAllGeometriesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("intersection")]
        public async Task<ActionResult<GeometryAnalysisResultDto>> ComputeIntersection([FromBody] AreaAnalysisDto analysisDto)
        {
            try
            {
                if (analysisDto.PolygonA == null || analysisDto.PolygonB == null)
                    return BadRequest(new { message = "Both polygons A and B are required for intersection analysis." });

                var result = await _geometryService.ComputeIntersectionAsync(analysisDto.PolygonA, analysisDto.PolygonB);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("union")]
        public async Task<ActionResult<GeometryAnalysisResultDto>> ComputeUnion([FromBody] AreaAnalysisDto analysisDto)
        {
            try
            {
                if (analysisDto.PolygonA == null || analysisDto.PolygonB == null)
                    return BadRequest(new { message = "Both polygons A and B are required for union analysis." });

                var result = await _geometryService.ComputeUnionAsync(analysisDto.PolygonA, analysisDto.PolygonB);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("union-three")]
        public async Task<ActionResult<GeometryAnalysisResultDto>> ComputeUnionOfThree([FromBody] AreaAnalysisDto analysisDto)
        {
            try
            {
                if (analysisDto.PolygonA == null || analysisDto.PolygonB == null || analysisDto.PolygonC == null)
                    return BadRequest(new { message = "All three polygons A, B, and C are required for union analysis." });

                var result = await _geometryService.ComputeUnionOfThreeAsync(analysisDto.PolygonA, analysisDto.PolygonB, analysisDto.PolygonC);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("name/{name}")]
        public async Task<ActionResult> DeleteGeometry(string name)
        {
            try
            {
                var result = await _geometryService.DeleteGeometryAsync(name);
                
                if (result)
                {
                    return Ok(new { message = "Geometry deleted successfully." });
                }
                return NotFound(new { message = "Geometry not found." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("clear-all")]
        public async Task<ActionResult> ClearAllGeometries()
        {
            try
            {
                var result = await _geometryService.ClearAllGeometriesAsync();
                
                if (result)
                {
                    return Ok(new { message = "All geometries cleared successfully." });
                }
                return Ok(new { message = "No geometries to clear." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
