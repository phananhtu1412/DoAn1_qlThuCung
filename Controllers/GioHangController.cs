using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class GioHangController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public GioHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var gioHang = await LayGioHangAsync();
            var model = new GioHangViewModel
            {
                ChiTietGioHangs = gioHang?.ChiTietGioHangs.ToList() ?? new List<ChiTietGioHang>()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(int sanPhamId, int soLuong = 1)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var sanPham = await _context.SanPhams.FindAsync(sanPhamId);
            if (sanPham == null || !sanPham.DangKinhDoanh)
            {
                return NotFound();
            }

            if (soLuong < 1)
            {
                soLuong = 1;
            }

            var gioHang = await _context.GioHangs
                .Include(x => x.ChiTietGioHangs)
                .FirstOrDefaultAsync(x => x.TaiKhoanId == TaiKhoanId!.Value);

            if (gioHang == null)
            {
                gioHang = new GioHang { TaiKhoanId = TaiKhoanId!.Value };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync();
            }

            var chiTiet = gioHang.ChiTietGioHangs.FirstOrDefault(x => x.SanPhamId == sanPhamId);
            int soLuongMoi = (chiTiet?.SoLuong ?? 0) + soLuong;

            if (soLuongMoi > sanPham.SoLuongTon)
            {
                TempData["Loi"] = $"Sản phẩm này chỉ còn {sanPham.SoLuongTon} sản phẩm trong kho.";
                return RedirectToAction(nameof(Index));
            }

            if (chiTiet == null)
            {
                _context.ChiTietGioHangs.Add(new ChiTietGioHang
                {
                    GioHangId = gioHang.GioHangId,
                    SanPhamId = sanPhamId,
                    SoLuong = soLuong,
                    DonGia = sanPham.Gia
                });
            }
            else
            {
                chiTiet.SoLuong = soLuongMoi;
                chiTiet.DonGia = sanPham.Gia;
            }

            gioHang.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đã thêm sản phẩm vào giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatSoLuong(int chiTietId, int soLuong)
        {
            if (!TaiKhoanId.HasValue)
            {
                return Unauthorized(new
                {
                    thanhCong = false,
                    thongBao = "Vui lòng đăng nhập."
                });
            }

            if (VaiTroHienTai != VaiTro.KhachHang)
            {
                return StatusCode(403, new
                {
                    thanhCong = false,
                    thongBao = "Chỉ khách hàng được sử dụng giỏ hàng."
                });
            }

            var chiTiet = await _context.ChiTietGioHangs
                .Include(x => x.GioHang)
                .Include(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.ChiTietGioHangId == chiTietId && x.GioHang!.TaiKhoanId == TaiKhoanId.Value);

            if (chiTiet == null || chiTiet.SanPham == null)
            {
                return NotFound(new { thanhCong = false, thongBao = "Không tìm thấy sản phẩm trong giỏ hàng." });
            }

            if (soLuong < 1)
            {
                return BadRequest(new { thanhCong = false, thongBao = "Số lượng tối thiểu là 1." });
            }

            if (soLuong > chiTiet.SanPham.SoLuongTon)
            {
                return BadRequest(new
                {
                    thanhCong = false,
                    thongBao = $"Sản phẩm này chỉ còn {chiTiet.SanPham.SoLuongTon} sản phẩm trong kho."
                });
            }

            chiTiet.SoLuong = soLuong;
            chiTiet.DonGia = chiTiet.SanPham.Gia;
            chiTiet.GioHang!.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();

            decimal tamTinh = await _context.ChiTietGioHangs
                .Where(x => x.GioHangId == chiTiet.GioHangId)
                .SumAsync(x => x.DonGia * x.SoLuong);

            int tongSoLuong = await _context.ChiTietGioHangs
                .Where(x => x.GioHangId == chiTiet.GioHangId)
                .SumAsync(x => x.SoLuong);

            return Json(new
            {
                thanhCong = true,
                thanhTien = chiTiet.DonGia * chiTiet.SoLuong,
                tamTinh,
                tongSoLuong
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var chiTiet = await _context.ChiTietGioHangs
                .Include(x => x.GioHang)
                .FirstOrDefaultAsync(x => x.ChiTietGioHangId == id && x.GioHang!.TaiKhoanId == TaiKhoanId!.Value);

            if (chiTiet != null)
            {
                _context.ChiTietGioHangs.Remove(chiTiet);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private Task<GioHang?> LayGioHangAsync()
        {
            return _context.GioHangs
                .Include(x => x.ChiTietGioHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.TaiKhoanId == TaiKhoanId!.Value);
        }
    }
}
