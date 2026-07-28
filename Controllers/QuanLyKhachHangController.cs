using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyKhachHangController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyKhachHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var check = YeuCauVaiTro(
                VaiTro.NhanVien,
                VaiTro.QuanTriVien
            );

            if (check != null)
            {
                return check;
            }

            var query = _context.TaiKhoans
                .Where(x => x.VaiTro == VaiTro.KhachHang)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.HoTen,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.TenDangNhap,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    x.Email.Contains(key) ||
                    x.SoDienThoai.Contains(key)
                );
            }

            ViewBag.TuKhoa = tuKhoa;

            var khachHangs = await query
                .Include(x => x.DonHangs)
                .Include(x => x.ThuCungs)
                .Include(x => x.LichHenKhachHangs)
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();

            return View(khachHangs);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauVaiTro(
                VaiTro.NhanVien,
                VaiTro.QuanTriVien
            );

            if (check != null)
            {
                return check;
            }

            var khachHang = await _context.TaiKhoans
                .Include(x => x.ThuCungs)
                .Include(x => x.DonHangs)
                .ThenInclude(x => x.ChiTietDonHangs)
                .Include(x => x.LichHenKhachHangs)
                .ThenInclude(x => x.ThuCung)
                .Include(x => x.LichHenKhachHangs)
                .ThenInclude(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .Include(x => x.LichHenKhachHangs)
                .ThenInclude(x => x.HoaDonDichVu)
                .FirstOrDefaultAsync(x =>
                    x.TaiKhoanId == id &&
                    x.VaiTro == VaiTro.KhachHang
                );

            return khachHang == null
                ? NotFound()
                : View(khachHang);
        }
    }
}
