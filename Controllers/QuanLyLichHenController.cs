using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyLichHenController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyLichHenController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? tuKhoa, string? trangThai, DateTime? ngay)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var query = _context.LichHens
                .Include(x => x.KhachHang)
                .Include(x => x.ThuCung)
                .Include(x => x.NhanVienPhuTrach)
                .Include(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(x.KhachHang!.HoTen, "Vietnamese_CI_AI"),
                        $"%{key}%"
                    ) ||
                    EF.Functions.Like(
                        EF.Functions.Collate(x.ThuCung!.TenThuCung, "Vietnamese_CI_AI"),
                        $"%{key}%"
                    ) ||
                    x.MaLichHen.Contains(key)
                );
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(x => x.TrangThai == trangThai);
            }

            if (ngay.HasValue)
            {
                query = query.Where(x => x.ThoiGianHen.Date == ngay.Value.Date);
            }

            ViewBag.NhanViens = await _context.TaiKhoans
                .Where(x =>
                    x.VaiTro == VaiTro.NhanVien &&
                    x.HoatDong
                )
                .OrderBy(x => x.HoTen)
                .ToListAsync();

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThai = trangThai;
            ViewBag.Ngay = ngay;

            var lichHens = await query
                .OrderByDescending(x => x.ThoiGianHen)
                .ToListAsync();

            return View(lichHens);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(
            int id,
            string trangThai,
            int? nhanVienPhuTrachId,
            string? ketQuaChamSoc
        )
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            string[] trangThaiHopLe =
            {
                TrangThaiLichHen.ChoXacNhan,
                TrangThaiLichHen.DaXacNhan,
                TrangThaiLichHen.DangThucHien,
                TrangThaiLichHen.HoanThanh,
                TrangThaiLichHen.DaHuy
            };

            if (!trangThaiHopLe.Contains(trangThai))
            {
                TempData["Loi"] = "Trạng thái lịch không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var lichHen = await _context.LichHens.FindAsync(id);

            if (lichHen == null)
            {
                return NotFound();
            }

            if (nhanVienPhuTrachId.HasValue)
            {
                bool nhanVienHopLe = await _context.TaiKhoans.AnyAsync(x =>
                    x.TaiKhoanId == nhanVienPhuTrachId.Value &&
                    x.VaiTro == VaiTro.NhanVien &&
                    x.HoatDong
                );

                if (!nhanVienHopLe)
                {
                    TempData["Loi"] = "Nhân viên phụ trách không hợp lệ.";
                    return RedirectToAction(nameof(Index));
                }

                bool trungLich = await _context.LichHens.AnyAsync(x =>
                    x.LichHenId != id &&
                    x.NhanVienPhuTrachId == nhanVienPhuTrachId &&
                    x.ThoiGianHen == lichHen.ThoiGianHen &&
                    x.TrangThai != TrangThaiLichHen.DaHuy
                );

                if (trungLich)
                {
                    TempData["Loi"] = "Nhân viên này đã có lịch ở khung giờ đã chọn.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (trangThai == TrangThaiLichHen.HoanThanh &&
                string.IsNullOrWhiteSpace(ketQuaChamSoc))
            {
                TempData["Loi"] = "Vui lòng nhập kết quả chăm sóc trước khi hoàn thành lịch.";
                return RedirectToAction(nameof(Index));
            }

            lichHen.TrangThai = trangThai;
            lichHen.NhanVienPhuTrachId = nhanVienPhuTrachId;
            lichHen.KetQuaChamSoc = ketQuaChamSoc?.Trim();

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật lịch chăm sóc thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
