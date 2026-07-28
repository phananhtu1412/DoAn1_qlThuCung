namespace DoAn1_QLThuCung.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] DinhDangChoPhep =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> LuuAnhAsync(IFormFile? file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("Ảnh không được vượt quá 5 MB.");
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!DinhDangChoPhep.Contains(extension))
            {
                throw new InvalidOperationException("Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP.");
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid():N}{extension}";
            string fullPath = Path.Combine(folderPath, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{folder}/{fileName}";
        }

        public void XoaAnh(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) ||
                !relativePath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string physicalPath = Path.Combine(
                _environment.WebRootPath,
                relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
            );

            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
            }
        }
    }
}
