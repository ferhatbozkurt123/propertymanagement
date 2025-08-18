using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REMS.API.DTOs;
using REMS.API.Interfaces;
using System.Security.Claims;

namespace REMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogService _logService;

        public PropertyController(IPropertyService propertyService, ILogService logService)
        {
            _propertyService = propertyService;
            _logService = logService;
        }

        [HttpPost]
        public async Task<ActionResult<PropertyResponseDto>> CreateProperty([FromBody] PropertyCreateDto createDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.CreatePropertyAsync(createDto, userId);
                return CreatedAtAction(nameof(GetPropertyById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyResponseDto>> GetPropertyById(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isAdmin = User.IsInRole("Admin");
                var result = await _propertyService.GetPropertyByIdAsync(id, isAdmin ? 0 : userId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-properties")]
        public async Task<ActionResult<IEnumerable<PropertyResponseDto>>> GetMyProperties([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.GetUserPropertiesAsync(userId, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<PropertyResponseDto>>> GetAllProperties([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _propertyService.GetAllPropertiesAsync(page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PropertyResponseDto>> UpdateProperty(int id, [FromBody] PropertyUpdateDto updateDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.UpdatePropertyAsync(id, updateDto, userId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProperty(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.DeletePropertyAsync(id, userId);
                
                if (result)
                {
                    return Ok(new { message = "Property deleted successfully." });
                }
                return NotFound(new { message = "Property not found." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("multiple")]
        public async Task<ActionResult> DeleteMultipleProperties([FromBody] int[] ids)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.DeleteMultiplePropertiesAsync(ids, userId);
                
                if (result)
                {
                    return Ok(new { message = "Properties deleted successfully." });
                }
                return NotFound(new { message = "No properties found to delete." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("filter")]
        public async Task<ActionResult<IEnumerable<PropertyResponseDto>>> FilterProperties([FromBody] PropertyFilterDto filterDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isAdmin = User.IsInRole("Admin");
                var result = await _propertyService.FilterPropertiesAsync(filterDto, userId, isAdmin);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("export/excel")]
        public async Task<ActionResult> ExportToExcel([FromBody] PropertyFilterDto filterDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isAdmin = User.IsInRole("Admin");
                var properties = await _propertyService.FilterPropertiesAsync(filterDto, userId, isAdmin);
                var fileName = await _propertyService.ExportToExcelAsync(properties);
                
                return Ok(new { fileName = fileName, message = "Export completed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("export/pdf")]
        public async Task<ActionResult> ExportToPdf([FromBody] PropertyFilterDto filterDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isAdmin = User.IsInRole("Admin");
                var properties = await _propertyService.FilterPropertiesAsync(filterDto, userId, isAdmin);
                var pdfBytes = await _propertyService.ExportToPdfAsync(properties);
                
                return File(pdfBytes, "application/pdf", $"Properties_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("import/excel")]
        public async Task<ActionResult> ImportFromExcel(IFormFile file)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _propertyService.ImportFromExcelAsync(file, userId);
                
                if (result)
                {
                    return Ok(new { message = "Properties imported successfully." });
                }
                return BadRequest(new { message = "Import failed. Please check the file format and data." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/upload-image")]
        public async Task<ActionResult> UploadPropertyImage(int id, IFormFile image)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var fileName = await _propertyService.UploadPropertyImageAsync(id, image, userId);
                return Ok(new { fileName = fileName, message = "Image uploaded successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-properties/count")]
        public async Task<ActionResult<int>> GetMyPropertiesCount()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var count = await _propertyService.GetUserPropertiesCountAsync(userId);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("all/count")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<int>> GetAllPropertiesCount()
        {
            try
            {
                var count = await _propertyService.GetAllPropertiesCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
