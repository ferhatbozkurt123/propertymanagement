using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REMS.API.DTOs;
using REMS.API.Interfaces;

namespace REMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class LogController : ControllerBase
    {
        private readonly ILogService _logService;

        public LogController(ILogService logService)
        {
            _logService = logService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogResponseDto>>> GetAllLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _logService.GetAllLogsAsync(page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("filter")]
        public async Task<ActionResult<IEnumerable<LogResponseDto>>> FilterLogs([FromBody] LogFilterDto filterDto)
        {
            try
            {
                var result = await _logService.FilterLogsAsync(filterDto, filterDto.Page, filterDto.PageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("export/excel")]
        public async Task<ActionResult> ExportToExcel([FromBody] LogFilterDto filterDto)
        {
            try
            {
                var logs = await _logService.FilterLogsAsync(filterDto, filterDto.Page, filterDto.PageSize);
                var fileName = await _logService.ExportLogsToExcelAsync(logs);
                
                return Ok(new { fileName = fileName, message = "Export completed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("export/pdf")]
        public async Task<ActionResult> ExportToPdf([FromBody] LogFilterDto filterDto)
        {
            try
            {
                var logs = await _logService.FilterLogsAsync(filterDto, filterDto.Page, filterDto.PageSize);
                var pdfBytes = await _logService.ExportLogsToPdfAsync(logs);
                
                return File(pdfBytes, "application/pdf", $"Logs_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalLogsCount()
        {
            try
            {
                var count = await _logService.GetTotalLogsCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("filtered-count")]
        public async Task<ActionResult<int>> GetFilteredLogsCount([FromQuery] LogFilterDto filterDto)
        {
            try
            {
                var count = await _logService.GetFilteredLogsCountAsync(filterDto);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
