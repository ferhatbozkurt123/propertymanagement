using REMS.API.DTOs;

namespace REMS.API.Interfaces
{
    public interface ILogService
    {
        Task<LogResponseDto> CreateLogAsync(LogCreateDto createDto);
        Task<IEnumerable<LogResponseDto>> GetAllLogsAsync(int page = 1, int pageSize = 10);
        Task<IEnumerable<LogResponseDto>> FilterLogsAsync(LogFilterDto filterDto, int page = 1, int pageSize = 10);
        Task<string> ExportLogsToExcelAsync(IEnumerable<LogResponseDto> logs);
        Task<byte[]> ExportLogsToPdfAsync(IEnumerable<LogResponseDto> logs);
        Task<int> GetTotalLogsCountAsync();
        Task<int> GetFilteredLogsCountAsync(LogFilterDto filterDto);
    }
}
