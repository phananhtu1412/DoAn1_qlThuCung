using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyDonHangController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyDonHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? trangThai, string? tuKhoa)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            var query = _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(x => x.TrangThaiDonHang == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();
                query = query.Where(x => x.MaDonHang.Contains(key) || x.HoTen.Contains(key) || x.SoDienThoai.Contains(key));
            }

            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;
            return View(await query.OrderByDescending(x => x.NgayDat).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            var donHang = await _context.DonHangs
                .Include(x => x.TaiKhoan)
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.DonHangId == id);

            return donHang == null ? NotFound() : View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(
            int id,
            string trangThaiDonHang,
            string trangThaiThanhToan,
            string? maGiaoDich
        )
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            string[] trangThaiDonHopLe =
            {
                TrangThaiDon.ChoXacNhan,
                TrangThaiDon.DaXacNhan,
                TrangThaiDon.DangGiaoHang,
                TrangThaiDon.DaHoanThanh,
                TrangThaiDon.DaHuy
            };

            string[] trangThaiThanhToanHopLe =
            {
                TrangThaiThanhToan.ChuaThanhToan,
                TrangThaiThanhToan.ChoXacNhanChuyenKhoan,
                TrangThaiThanhToan.DaThanhToan,
                TrangThaiThanhToan.ThanhToanThatBai
            };

            if (!trangThaiDonHopLe.Contains(trangThaiDonHang) ||
                !trangThaiThanhToanHopLe.Contains(trangThaiThanhToan))
            {
                TempData["Loi"] = "Trạng thái đơn hàng hoặc thanh toán không hợp lệ.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            var donHang = await _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.DonHangId == id);

            if (donHang == null)
            {
                return NotFound();
            }

            if (donHang.TrangThaiDonHang == TrangThaiDon.DaHuy &&
                trangThaiDonHang != TrangThaiDon.DaHuy)
            {
                TempData["Loi"] = "Đơn hàng đã hủy không thể chuyển sang trạng thái khác.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (trangThaiDonHang == TrangThaiDon.DaHuy &&
                    donHang.TrangThaiDonHang != TrangThaiDon.DaHuy)
                {
                    foreach (var chiTiet in donHang.ChiTietDonHangs)
                    {
                        if (chiTiet.SanPham != null)
                        {
                            chiTiet.SanPham.SoLuongTon += chiTiet.SoLuong;
                        }
                    }
                }

                donHang.TrangThaiDonHang = trangThaiDonHang;
                donHang.TrangThaiThanhToan = trangThaiThanhToan;
                donHang.MaGiaoDich = maGiaoDich?.Trim();

                if (trangThaiDonHang == TrangThaiDon.DaHoanThanh &&
                    !donHang.NgayHoanThanh.HasValue)
                {
                    donHang.NgayHoanThanh = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["ThanhCong"] = "Cập nhật đơn hàng thành công.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Loi"] = "Không thể cập nhật đơn hàng. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
