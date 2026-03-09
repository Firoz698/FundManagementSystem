namespace FundManagementSystem.Helpers
{
    public static class ImageHelper
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public static async Task<(bool Success, string? FileName, string? Error)> UploadImageAsync(
            IFormFile file, string subFolder, string webRootPath)
        {
            if (file == null || file.Length == 0)
                return (false, null, "No file selected");

            if (file.Length > MaxFileSize)
                return (false, null, "File size must be less than 5MB");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return (false, null, "Only image files (jpg, jpeg, png, gif, webp) are allowed");

            var uploadPath = Path.Combine(webRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadPath);

            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadPath, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return (true, $"/uploads/{subFolder}/{uniqueName}", null);
        }

        public static void DeleteImage(string? imagePath, string webRootPath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;
            var fullPath = Path.Combine(webRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
