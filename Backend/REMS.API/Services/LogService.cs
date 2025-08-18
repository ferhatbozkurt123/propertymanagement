using Microsoft.EntityFrameworkCore;
using REMS.API.Data;
using REMS.API.DTOs;
using REMS.API.Interfaces;
using REMS.API.Models;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Text;

namespace REMS.API.Services
{
    public class LogService : ILogService
    {
        private readonly REMSDbContext _context;

        public LogService(REMSDbContext context)
        {
            _context = context;
        }

        public async Task<LogResponseDto> CreateLogAsync(LogCreateDto createDto)
        {
            var log = new Log
            {
                UserId = createDto.UserId,
                OperationType = createDto.OperationType,
                Description = createDto.Description,
                Status = createDto.Status,
                UserIP = createDto.UserIP,
                Timestamp = DateTime.UtcNow
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();

            return new LogResponseDto
            {
                Id = log.Id,
                UserId = log.UserId,
                UserName = log.User?.Name ?? "Unknown",
                OperationType = log.OperationType,
                Description = log.Description,
                Status = log.Status,
                UserIP = log.UserIP,
                Timestamp = log.Timestamp
            };
        }

        public async Task<IEnumerable<LogResponseDto>> GetAllLogsAsync(int page = 1, int pageSize = 10)
        {
            var logs = await _context.Logs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LogResponseDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    UserName = l.User.Name,
                    OperationType = l.OperationType,
                    Description = l.Description,
                    Status = l.Status,
                    UserIP = l.UserIP,
                    Timestamp = l.Timestamp
                })
                .ToListAsync();

            return logs;
        }

        public async Task<IEnumerable<LogResponseDto>> FilterLogsAsync(LogFilterDto filterDto, int page = 1, int pageSize = 10)
        {
            var query = _context.Logs.Include(l => l.User).AsQueryable();

            if (filterDto.UserId.HasValue)
                query = query.Where(l => l.UserId == filterDto.UserId.Value);

            if (!string.IsNullOrEmpty(filterDto.Status))
                query = query.Where(l => l.Status == filterDto.Status);

            if (!string.IsNullOrEmpty(filterDto.OperationType))
                query = query.Where(l => l.OperationType == filterDto.OperationType);

            if (!string.IsNullOrEmpty(filterDto.Description))
                query = query.Where(l => l.Description.Contains(filterDto.Description));

            if (!string.IsNullOrEmpty(filterDto.UserIP))
                query = query.Where(l => l.UserIP == filterDto.UserIP);

            if (filterDto.StartDate.HasValue)
                query = query.Where(l => l.Timestamp >= filterDto.StartDate.Value);

            if (filterDto.EndDate.HasValue)
                query = query.Where(l => l.Timestamp <= filterDto.EndDate.Value);

            var logs = await query
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LogResponseDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    UserName = l.User.Name,
                    OperationType = l.OperationType,
                    Description = l.Description,
                    Status = l.Status,
                    UserIP = l.UserIP,
                    Timestamp = l.Timestamp
                })
                .ToListAsync();

            return logs;
        }

        public async Task<string> ExportLogsToExcelAsync(IEnumerable<LogResponseDto> logs)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Logs");

            // Add headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "User ID";
            worksheet.Cells[1, 3].Value = "User Name";
            worksheet.Cells[1, 4].Value = "Operation Type";
            worksheet.Cells[1, 5].Value = "Description";
            worksheet.Cells[1, 6].Value = "Status";
            worksheet.Cells[1, 7].Value = "User IP";
            worksheet.Cells[1, 8].Value = "Timestamp";

            // Style headers
            using (var range = worksheet.Cells[1, 1, 1, 8])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Add data
            var row = 2;
            foreach (var log in logs)
            {
                worksheet.Cells[row, 1].Value = log.Id;
                worksheet.Cells[row, 2].Value = log.UserId;
                worksheet.Cells[row, 3].Value = log.UserName;
                worksheet.Cells[row, 4].Value = log.OperationType;
                worksheet.Cells[row, 5].Value = log.Description;
                worksheet.Cells[row, 6].Value = log.Status;
                worksheet.Cells[row, 7].Value = log.UserIP;
                worksheet.Cells[row, 8].Value = log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            var fileName = $"Logs_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine("Uploads", fileName);
            
            await package.SaveAsAsync(new FileInfo(filePath));
            return fileName;
        }

        public async Task<byte[]> ExportLogsToPdfAsync(IEnumerable<LogResponseDto> logs)
        {
            using var memoryStream = new MemoryStream();
            var document = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            var writer = PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            // Add title
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var title = new Paragraph("System Logs Report", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph(" "));

            // Add table
            var table = new PdfPTable(8);
            table.WidthPercentage = 100;

            // Add headers
            var headers = new[] { "ID", "User ID", "User Name", "Operation", "Description", "Status", "IP", "Timestamp" };
            foreach (var header in headers)
            {
                var cell = new PdfPCell(new Phrase(header, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

            // Add data
            foreach (var log in logs)
            {
                table.AddCell(log.Id.ToString());
                table.AddCell(log.UserId.ToString());
                table.AddCell(log.UserName);
                table.AddCell(log.OperationType);
                table.AddCell(log.Description);
                table.AddCell(log.Status);
                table.AddCell(log.UserIP);
                table.AddCell(log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            document.Add(table);
            document.Close();

            return memoryStream.ToArray();
        }

        public async Task<int> GetTotalLogsCountAsync()
        {
            return await _context.Logs.CountAsync();
        }

        public async Task<int> GetFilteredLogsCountAsync(LogFilterDto filterDto)
        {
            var query = _context.Logs.AsQueryable();

            if (filterDto.UserId.HasValue)
                query = query.Where(l => l.UserId == filterDto.UserId.Value);

            if (!string.IsNullOrEmpty(filterDto.Status))
                query = query.Where(l => l.Status == filterDto.Status);

            if (!string.IsNullOrEmpty(filterDto.OperationType))
                query = query.Where(l => l.OperationType == filterDto.OperationType);

            if (!string.IsNullOrEmpty(filterDto.Description))
                query = query.Where(l => l.Description.Contains(filterDto.Description));

            if (!string.IsNullOrEmpty(filterDto.UserIP))
                query = query.Where(l => l.UserIP == filterDto.UserIP);

            if (filterDto.StartDate.HasValue)
                query = query.Where(l => l.Timestamp >= filterDto.StartDate.Value);

            if (filterDto.EndDate.HasValue)
                query = query.Where(l => l.Timestamp <= filterDto.EndDate.Value);

            return await query.CountAsync();
        }
    }
}
