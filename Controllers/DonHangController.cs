using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class DonHangController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public DonHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> LichSu(string? trangThai, string? maDon)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var query = _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .Where(x => x.TaiKhoanId == TaiKhoanId!.Value)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(x => x.TrangThaiDonHang == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(maDon))
            {
                string key = maDon.Trim();
                query = query.Where(x => x.MaDonHang.Contains(key));
            }

            ViewBag.TrangThai = trangThai;
            ViewBag.MaDon = maDon;
            return View(await query.OrderByDescending(x => x.NgayDat).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var donHang = await _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.DonHangId == id && x.TaiKhoanId == TaiKhoanId!.Value);

            return donHang == null ? NotFound() : View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var donHang = await _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.DonHangId == id && x.TaiKhoanId == TaiKhoanId!.Value);

            if (donHang == null)
            {
                return NotFound();
            }

            if (donHang.TrangThaiDonHang != TrangThaiDon.ChoXacNhan)
            {
                TempData["Loi"] = "Chỉ có thể hủy đơn hàng đang chờ xác nhận.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                donHang.TrangThaiDonHang = TrangThaiDon.DaHuy;
                foreach (var item in donHang.ChiTietDonHangs)
                {
                    if (item.SanPham != null)
                    {
                        item.SanPham.SoLuongTon += item.SoLuong;
                    }
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                TempData["ThanhCong"] = "Đã hủy đơn hàng.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Loi"] = "Không thể hủy đơn hàng. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
