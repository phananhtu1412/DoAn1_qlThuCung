using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyThuCungController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyThuCungController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? tuKhoa,
            string? loai
        )
        {
            var check = YeuCauVaiTro(
                VaiTro.NhanVien,
                VaiTro.QuanTriVien
            );

            if (check != null)
            {
                return check;
            }

            var query = _context.ThuCungs
                .Include(x => x.TaiKhoan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.TenThuCung,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.TaiKhoan!.HoTen,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    (x.Giong != null &&
                     EF.Functions.Like(
                        EF.Functions.Collate(
                            x.Giong,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                     ))
                );
            }

            if (!string.IsNullOrWhiteSpace(loai))
            {
                query = query.Where(x => x.Loai == loai);
            }

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.Loai = loai;

            var thuCungs = await query
                .OrderBy(x => x.TenThuCung)
                .ToListAsync();

            return View(thuCungs);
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

            var thuCung = await _context.ThuCungs
                .Include(x => x.TaiKhoan)
                .Include(x => x.LichHens)
                .ThenInclude(x => x.NhanVienPhuTrach)
                .Include(x => x.LichHens)
                .ThenInclude(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .Include(x => x.LichHens)
                .ThenInclude(x => x.HoaDonDichVu)
                .FirstOrDefaultAsync(x => x.ThuCungId == id);

            return thuCung == null
                ? NotFound()
                : View(thuCung);
        }
    }
}
