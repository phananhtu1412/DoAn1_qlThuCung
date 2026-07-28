using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.Services;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class ThuCungController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileStorage;

        public ThuCungController(ApplicationDbContext context, IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<IActionResult> Index(string? trangThai)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var query = _context.ThuCungs.Where(x => x.TaiKhoanId == TaiKhoanId!.Value);

            if (trangThai == "dang-theo-doi")
            {
                query = query.Where(x => x.DangTheoDoi);
            }
            if (trangThai == "da-luu-tru")
            {
                query = query.Where(x => !x.DangTheoDoi);
            }

            ViewBag.TrangThai = trangThai;
            return View(await query.OrderByDescending(x => x.NgayTao).ToListAsync());
        }

        [HttpGet]
        public IActionResult Them()
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            return check ?? View(new ThuCungFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(ThuCungFormViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? hinhAnh = null;
            try
            {
                hinhAnh = await _fileStorage.LuuAnhAsync(model.TepAnh, "pets");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.TepAnh), ex.Message);
                return View(model);
            }

            var thuCung = new ThuCung
            {
                TenThuCung = model.TenThuCung.Trim(),
                Loai = model.Loai.Trim(),
                Giong = model.Giong?.Trim(),
                GioiTinh = model.GioiTinh?.Trim(),
                NgaySinh = model.NgaySinh,
                CanNang = model.CanNang,
                MauLong = model.MauLong?.Trim(),
                GhiChu = model.GhiChu?.Trim(),
                HinhAnh = hinhAnh ?? "/images/pet-default.svg",
                TaiKhoanId = TaiKhoanId!.Value
            };

            _context.ThuCungs.Add(thuCung);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Thêm thú cưng thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sua(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var thuCung = await _context.ThuCungs.FirstOrDefaultAsync(x => x.ThuCungId == id && x.TaiKhoanId == TaiKhoanId!.Value);
            if (thuCung == null)
            {
                return NotFound();
            }

            return View(new ThuCungFormViewModel
            {
                ThuCungId = thuCung.ThuCungId,
                TenThuCung = thuCung.TenThuCung,
                Loai = thuCung.Loai,
                Giong = thuCung.Giong,
                GioiTinh = thuCung.GioiTinh,
                NgaySinh = thuCung.NgaySinh,
                CanNang = thuCung.CanNang,
                MauLong = thuCung.MauLong,
                GhiChu = thuCung.GhiChu,
                HinhAnhHienTai = thuCung.HinhAnh
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, ThuCungFormViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }
            if (id != model.ThuCungId)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var thuCung = await _context.ThuCungs.FirstOrDefaultAsync(x => x.ThuCungId == id && x.TaiKhoanId == TaiKhoanId!.Value);
            if (thuCung == null)
            {
                return NotFound();
            }

            try
            {
                string? anhMoi = await _fileStorage.LuuAnhAsync(model.TepAnh, "pets");
                if (!string.IsNullOrWhiteSpace(anhMoi))
                {
                    _fileStorage.XoaAnh(thuCung.HinhAnh);
                    thuCung.HinhAnh = anhMoi;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.TepAnh), ex.Message);
                return View(model);
            }

            thuCung.TenThuCung = model.TenThuCung.Trim();
            thuCung.Loai = model.Loai.Trim();
            thuCung.Giong = model.Giong?.Trim();
            thuCung.GioiTinh = model.GioiTinh?.Trim();
            thuCung.NgaySinh = model.NgaySinh;
            thuCung.CanNang = model.CanNang;
            thuCung.MauLong = model.MauLong?.Trim();
            thuCung.GhiChu = model.GhiChu?.Trim();

            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật thú cưng thành công.";
            return RedirectToAction(nameof(Index));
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

            var thuCung = await _context.ThuCungs.FirstOrDefaultAsync(x => x.ThuCungId == id && x.TaiKhoanId == TaiKhoanId!.Value);
            if (thuCung != null)
            {
                thuCung.DangTheoDoi = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> HoSo(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);
            if (check != null)
            {
                return check;
            }

            var thuCung = await _context.ThuCungs
                .Include(x => x.TaiKhoan)
                .Include(x => x.LichHens)
                .ThenInclude(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .Include(x => x.LichHens)
                .ThenInclude(x => x.HoaDonDichVu)
                .FirstOrDefaultAsync(x =>
                    x.ThuCungId == id &&
                    x.TaiKhoanId == TaiKhoanId!.Value
                );

            return thuCung == null ? NotFound() : View(thuCung);
        }
    }
}
