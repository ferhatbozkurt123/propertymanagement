using REMS.API.DTOs;
using Microsoft.AspNetCore.Http;

namespace REMS.API.Interfaces
{
    public interface IPropertyService
    {
        Task<PropertyResponseDto> CreatePropertyAsync(PropertyCreateDto createDto, int userId);
        Task<PropertyResponseDto> GetPropertyByIdAsync(int id, int userId);
        Task<IEnumerable<PropertyResponseDto>> GetUserPropertiesAsync(int userId, int page = 1, int pageSize = 10);
        Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync(int page = 1, int pageSize = 10);
        Task<PropertyResponseDto> UpdatePropertyAsync(int id, PropertyUpdateDto updateDto, int userId);
        Task<bool> DeletePropertyAsync(int id, int userId);
        Task<bool> DeleteMultiplePropertiesAsync(int[] ids, int userId);
        Task<IEnumerable<PropertyResponseDto>> FilterPropertiesAsync(PropertyFilterDto filterDto, int userId, bool isAdmin);
        Task<string> ExportToExcelAsync(IEnumerable<PropertyResponseDto> properties);
        Task<byte[]> ExportToPdfAsync(IEnumerable<PropertyResponseDto> properties);
        Task<bool> ImportFromExcelAsync(IFormFile file, int userId);
        Task<string> UploadPropertyImageAsync(int propertyId, IFormFile image, int userId);
        Task<int> GetUserPropertiesCountAsync(int userId);
        Task<int> GetAllPropertiesCountAsync();
    }
}
