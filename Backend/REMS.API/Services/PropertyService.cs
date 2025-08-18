using Microsoft.EntityFrameworkCore;
using REMS.API.Data;
using REMS.API.DTOs;
using REMS.API.Helpers;
using REMS.API.Interfaces;
using REMS.API.Models;
using NetTopologySuite.Geometries;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace REMS.API.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly REMSDbContext _context;
        private readonly FileHelper _fileHelper;
        private readonly ILogService _logService;

        public PropertyService(REMSDbContext context, FileHelper fileHelper, ILogService logService)
        {
            _context = context;
            _fileHelper = fileHelper;
            _logService = logService;
        }

        public async Task<PropertyResponseDto> CreatePropertyAsync(PropertyCreateDto createDto, int userId)
        {
            var property = new Property
            {
                City = createDto.City,
                District = createDto.District,
                Neighborhood = createDto.Neighborhood,
                ParcelNumber = createDto.ParcelNumber,
                LotNumber = createDto.LotNumber,
                Address = createDto.Address,
                PropertyType = createDto.PropertyType,
                Coordinates = createDto.Coordinates,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            return new PropertyResponseDto
            {
                Id = property.Id,
                City = property.City,
                District = property.District,
                Neighborhood = property.Neighborhood,
                ParcelNumber = property.ParcelNumber,
                LotNumber = property.LotNumber,
                Address = property.Address,
                PropertyType = property.PropertyType.ToString(),
                Coordinates = property.Coordinates,
                ImagePath = property.ImagePath,
                UserId = property.UserId,
                UserName = property.User != null ? property.User.Name : "Unknown",
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }

        public async Task<PropertyResponseDto> GetPropertyByIdAsync(int id, int userId)
        {
            var property = await _context.Properties
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id && (p.UserId == userId || userId == 0));

            if (property == null)
                throw new KeyNotFoundException("Property not found.");

            return new PropertyResponseDto
            {
                Id = property.Id,
                City = property.City,
                District = property.District,
                Neighborhood = property.Neighborhood,
                ParcelNumber = property.ParcelNumber,
                LotNumber = property.LotNumber,
                Address = property.Address,
                PropertyType = property.PropertyType.ToString(),
                Coordinates = property.Coordinates,
                ImagePath = property.ImagePath,
                UserId = property.UserId,
                UserName = property.User != null ? property.User.Name : "Unknown",
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }

        public async Task<IEnumerable<PropertyResponseDto>> GetUserPropertiesAsync(int userId, int page = 1, int pageSize = 10)
        {
            var properties = await _context.Properties
                .Include(p => p.User)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PropertyResponseDto
                {
                    Id = p.Id,
                    City = p.City,
                    District = p.District,
                    Neighborhood = p.Neighborhood,
                    ParcelNumber = p.ParcelNumber,
                    LotNumber = p.LotNumber,
                    Address = p.Address,
                    PropertyType = p.PropertyType.ToString(),
                    Coordinates = p.Coordinates,
                    ImagePath = p.ImagePath,
                    UserId = p.UserId,
                    UserName = p.User != null ? p.User.Name : "Unknown",
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return properties;
        }

        public async Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync(int page = 1, int pageSize = 10)
        {
            var properties = await _context.Properties
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PropertyResponseDto
                {
                    Id = p.Id,
                    City = p.City,
                    District = p.District,
                    Neighborhood = p.Neighborhood,
                    ParcelNumber = p.ParcelNumber,
                    LotNumber = p.LotNumber,
                    Address = p.Address,
                    PropertyType = p.PropertyType.ToString(),
                    Coordinates = p.Coordinates,
                    ImagePath = p.ImagePath,
                    UserId = p.UserId,
                    UserName = p.User != null ? p.User.Name : "Unknown",
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return properties;
        }

        public async Task<PropertyResponseDto> UpdatePropertyAsync(int id, PropertyUpdateDto updateDto, int userId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (property == null)
                throw new KeyNotFoundException("Property not found.");

            property.City = updateDto.City;
            property.District = updateDto.District;
            property.Neighborhood = updateDto.Neighborhood;
            property.ParcelNumber = updateDto.ParcelNumber;
            property.LotNumber = updateDto.LotNumber;
            property.Address = updateDto.Address;
            property.PropertyType = updateDto.PropertyType;
            property.Coordinates = updateDto.Coordinates;
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new PropertyResponseDto
            {
                Id = property.Id,
                City = property.City,
                District = property.District,
                Neighborhood = property.Neighborhood,
                ParcelNumber = property.ParcelNumber,
                LotNumber = property.LotNumber,
                Address = property.Address,
                PropertyType = property.PropertyType.ToString(),
                Coordinates = property.Coordinates,
                ImagePath = property.ImagePath,
                UserId = property.UserId,
                UserName = property.User != null ? property.User.Name : "Unknown",
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }

        public async Task<bool> DeletePropertyAsync(int id, int userId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (property == null)
                return false;

            // Delete associated image if exists
            if (!string.IsNullOrEmpty(property.ImagePath))
            {
                _fileHelper.DeleteFile(property.ImagePath);
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteMultiplePropertiesAsync(int[] ids, int userId)
        {
            var properties = await _context.Properties
                .Where(p => ids.Contains(p.Id) && p.UserId == userId)
                .ToListAsync();

            if (!properties.Any())
                return false;

            // Delete associated images
            foreach (var property in properties)
            {
                if (!string.IsNullOrEmpty(property.ImagePath))
                {
                    _fileHelper.DeleteFile(property.ImagePath);
                }
            }

            _context.Properties.RemoveRange(properties);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<PropertyResponseDto>> FilterPropertiesAsync(PropertyFilterDto filterDto, int userId, bool isAdmin)
        {
            var query = _context.Properties.Include(p => p.User).AsQueryable();

            // Apply user filter based on role
            if (!isAdmin)
                query = query.Where(p => p.UserId == userId);

            if (!string.IsNullOrEmpty(filterDto.City))
                query = query.Where(p => p.City.Contains(filterDto.City));

            if (!string.IsNullOrEmpty(filterDto.District))
                query = query.Where(p => p.District.Contains(filterDto.District));

            if (!string.IsNullOrEmpty(filterDto.Neighborhood))
                query = query.Where(p => p.Neighborhood.Contains(filterDto.Neighborhood));

            if (!string.IsNullOrEmpty(filterDto.ParcelNumber))
                query = query.Where(p => p.ParcelNumber.Contains(filterDto.ParcelNumber));

            if (!string.IsNullOrEmpty(filterDto.LotNumber))
                query = query.Where(p => p.LotNumber.Contains(filterDto.LotNumber));

            if (!string.IsNullOrEmpty(filterDto.Address))
                query = query.Where(p => p.Address.Contains(filterDto.Address));

            if (!string.IsNullOrEmpty(filterDto.PropertyType))
                query = query.Where(p => p.PropertyType.ToString() == filterDto.PropertyType);

            if (filterDto.UserId.HasValue && isAdmin)
                query = query.Where(p => p.UserId == filterDto.UserId.Value);

            var properties = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PropertyResponseDto
                {
                    Id = p.Id,
                    City = p.City,
                    District = p.District,
                    Neighborhood = p.Neighborhood,
                    ParcelNumber = p.ParcelNumber,
                    LotNumber = p.LotNumber,
                    Address = p.Address,
                    PropertyType = p.PropertyType.ToString(),
                    Coordinates = p.Coordinates,
                    ImagePath = p.ImagePath,
                    UserId = p.UserId,
                    UserName = p.User != null ? p.User.Name : "Unknown",
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return properties;
        }

        public async Task<string> ExportToExcelAsync(IEnumerable<PropertyResponseDto> properties)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Properties");

            // Add headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "City";
            worksheet.Cells[1, 3].Value = "District";
            worksheet.Cells[1, 4].Value = "Neighborhood";
            worksheet.Cells[1, 5].Value = "Parcel Number";
            worksheet.Cells[1, 6].Value = "Lot Number";
            worksheet.Cells[1, 7].Value = "Address";
            worksheet.Cells[1, 8].Value = "Property Type";
            worksheet.Cells[1, 9].Value = "Owner";
            worksheet.Cells[1, 10].Value = "Created Date";

            // Style headers
            using (var range = worksheet.Cells[1, 1, 1, 10])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Add data
            var row = 2;
            foreach (var property in properties)
            {
                worksheet.Cells[row, 1].Value = property.Id;
                worksheet.Cells[row, 2].Value = property.City;
                worksheet.Cells[row, 3].Value = property.District;
                worksheet.Cells[row, 4].Value = property.Neighborhood;
                worksheet.Cells[row, 5].Value = property.ParcelNumber;
                worksheet.Cells[row, 6].Value = property.LotNumber;
                worksheet.Cells[row, 7].Value = property.Address;
                worksheet.Cells[row, 8].Value = property.PropertyType;
                worksheet.Cells[row, 9].Value = property.UserName;
                worksheet.Cells[row, 10].Value = property.CreatedAt.ToString("yyyy-MM-dd");
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            var fileName = $"Properties_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine("Uploads", fileName);
            
            await package.SaveAsAsync(new FileInfo(filePath));
            return fileName;
        }

        public async Task<byte[]> ExportToPdfAsync(IEnumerable<PropertyResponseDto> properties)
        {
            using var memoryStream = new MemoryStream();
            var document = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            var writer = PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            // Add title
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var title = new Paragraph("Properties Report", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph(" "));

            // Add table
            var table = new PdfPTable(10);
            table.WidthPercentage = 100;

            // Add headers
            var headers = new[] { "ID", "City", "District", "Neighborhood", "Parcel", "Lot", "Address", "Type", "Owner", "Created" };
            foreach (var header in headers)
            {
                var cell = new PdfPCell(new Phrase(header, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8)));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

            // Add data
            foreach (var property in properties)
            {
                table.AddCell(property.Id.ToString());
                table.AddCell(property.City);
                table.AddCell(property.District);
                table.AddCell(property.Neighborhood);
                table.AddCell(property.ParcelNumber);
                table.AddCell(property.LotNumber);
                table.AddCell(property.Address);
                table.AddCell(property.PropertyType);
                table.AddCell(property.UserName);
                table.AddCell(property.CreatedAt.ToString("yyyy-MM-dd"));
            }

            document.Add(table);
            document.Close();

            return memoryStream.ToArray();
        }

        public async Task<bool> ImportFromExcelAsync(IFormFile file, int userId)
        {
            // This is a simplified implementation
            // In a real application, you would need to parse the Excel file and validate the data
            throw new NotImplementedException("Excel import functionality will be implemented in the next phase.");
        }

        public async Task<string> UploadPropertyImageAsync(int propertyId, IFormFile image, int userId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId && p.UserId == userId);

            if (property == null)
                throw new KeyNotFoundException("Property not found.");

            // Delete old image if exists
            if (!string.IsNullOrEmpty(property.ImagePath))
            {
                _fileHelper.DeleteFile(property.ImagePath);
            }

            // Save new image
            var fileName = await _fileHelper.SaveFileAsync(image);
            property.ImagePath = fileName;
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return fileName;
        }

        public async Task<int> GetUserPropertiesCountAsync(int userId)
        {
            return await _context.Properties.CountAsync(p => p.UserId == userId);
        }

        public async Task<int> GetAllPropertiesCountAsync()
        {
            return await _context.Properties.CountAsync();
        }
    }
}
