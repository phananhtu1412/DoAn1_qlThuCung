namespace DoAn1_QLThuCung.Services
{
    public interface IFileStorageService
    {
        Task<string?> LuuAnhAsync(IFormFile? file, string folder);

        void XoaAnh(string? relativePath);
    }
}
