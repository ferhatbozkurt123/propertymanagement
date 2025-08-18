using Microsoft.AspNetCore.Http;

namespace REMS.API.Helpers
{
    public class FileHelper
    {
        private readonly IConfiguration _configuration;
        private readonly string _uploadPath;

        public FileHelper(IConfiguration configuration)
        {
            _configuration = configuration;
            _uploadPath = _configuration["FileUpload:UploadPath"] ?? "Uploads";
            
            // Create upload directory if it doesn't exist
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string?> SaveFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            // Validate file size
            var maxSizeMB = Convert.ToInt32(_configuration["FileUpload:MaxFileSizeMB"] ?? "100");
            if (file.Length > maxSizeMB * 1024 * 1024)
                throw new InvalidOperationException($"File size exceeds {maxSizeMB}MB limit.");

            // Validate file extension
            var allowedExtensions = _configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>() ?? new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(fileExtension))
                throw new InvalidOperationException($"File type {fileExtension} is not allowed.");

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_uploadPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        public void DeleteFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            var filePath = Path.Combine(_uploadPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public string GetFilePath(string fileName)
        {
            return Path.Combine(_uploadPath, fileName);
        }
    }
}
