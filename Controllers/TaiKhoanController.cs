using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.Services;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class TaiKhoanController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileStorage;

        public TaiKhoanController(
            ApplicationDbContext context,
            IFileStorageService fileStorage
        )
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            return View(new DangKyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            model.HoTen = (model.HoTen ?? string.Empty).Trim();
            model.TenDangNhap = (model.TenDangNhap ?? string.Empty).Trim().ToLower();
            model.Email = (model.Email ?? string.Empty).Trim().ToLower();
            model.SoDienThoai = (model.SoDienThoai ?? string.Empty).Trim();
            model.DiaChi = (model.DiaChi ?? string.Empty).Trim();

            if (await _context.TaiKhoans.AnyAsync(
                x => x.TenDangNhap == model.TenDangNhap))
            {
                ModelState.AddModelError(
                    nameof(model.TenDangNhap),
                    "Tên đăng nhập này đã được sử dụng."
                );
            }

            if (await _context.TaiKhoans.AnyAsync(
                x => x.Email == model.Email))
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Email này đã được sử dụng."
                );
            }

            if (await _context.TaiKhoans.AnyAsync(
                x => x.SoDienThoai == model.SoDienThoai))
            {
                ModelState.AddModelError(
                    nameof(model.SoDienThoai),
                    "Số điện thoại này đã được sử dụng."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var taiKhoan = new TaiKhoan
                {
                    HoTen = model.HoTen,
                    TenDangNhap = model.TenDangNhap,
                    Email = model.Email,
                    SoDienThoai = model.SoDienThoai,
                    DiaChi = model.DiaChi,
                    MatKhau = model.MatKhau,
                    VaiTro = VaiTro.KhachHang,
                    HoatDong = true
                };

                _context.TaiKhoans.Add(taiKhoan);
                await _context.SaveChangesAsync();

                _context.GioHangs.Add(new GioHang
                {
                    TaiKhoanId = taiKhoan.TaiKhoanId
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["ThanhCong"] =
                    "Đăng ký tài khoản thành công. Vui lòng đăng nhập.";

                return RedirectToAction(nameof(DangNhap));
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Không thể tạo tài khoản. Vui lòng thử lại."
                );

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult DangNhap(string? returnUrl)
        {
            return View(new DangNhapViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string tenDangNhap = model.TenDangNhap.Trim().ToLower();

            var taiKhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(x =>
                    x.TenDangNhap == tenDangNhap &&
                    x.MatKhau == model.MatKhau
                );

            if (taiKhoan == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tên đăng nhập hoặc mật khẩu không chính xác."
                );

                return View(model);
            }

            if (!taiKhoan.HoatDong)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên."
                );

                return View(model);
            }

            HttpContext.Session.SetInt32(
                "TaiKhoanId",
                taiKhoan.TaiKhoanId
            );

            HttpContext.Session.SetInt32(
                "VaiTro",
                taiKhoan.VaiTro
            );

            HttpContext.Session.SetString(
                "HoTen",
                taiKhoan.HoTen
            );

            HttpContext.Session.SetString(
                "TenDangNhap",
                taiKhoan.TenDangNhap
            );

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            if (taiKhoan.VaiTro == VaiTro.NhanVien ||
                taiKhoan.VaiTro == VaiTro.QuanTriVien)
            {
                return RedirectToAction("Index", "QuanTri");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> HoSo()
        {
            var check = YeuCauDangNhap();

            if (check != null)
            {
                return check;
            }

            var taiKhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(x =>
                    x.TaiKhoanId == TaiKhoanId!.Value
                );

            return taiKhoan == null
                ? NotFound()
                : View(taiKhoan);
        }

        [HttpGet]
        public async Task<IActionResult> SuaHoSo()
        {
            var check = YeuCauDangNhap();

            if (check != null)
            {
                return check;
            }

            var taiKhoan = await _context.TaiKhoans
                .FindAsync(TaiKhoanId!.Value);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            return View(new SuaHoSoViewModel
            {
                HoTen = taiKhoan.HoTen,
                SoDienThoai = taiKhoan.SoDienThoai,
                DiaChi = taiKhoan.DiaChi,
                AnhHienTai = taiKhoan.AnhDaiDien
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaHoSo(SuaHoSoViewModel model)
        {
            var check = YeuCauDangNhap();

            if (check != null)
            {
                return check;
            }

            int id = TaiKhoanId!.Value;
            model.HoTen = (model.HoTen ?? string.Empty).Trim();
            model.SoDienThoai = (model.SoDienThoai ?? string.Empty).Trim();
            model.DiaChi = model.DiaChi?.Trim();

            if (await _context.TaiKhoans.AnyAsync(x =>
                x.SoDienThoai == model.SoDienThoai &&
                x.TaiKhoanId != id
            ))
            {
                ModelState.AddModelError(
                    nameof(model.SoDienThoai),
                    "Số điện thoại này đã được sử dụng."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(id);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            try
            {
                string? anhMoi = await _fileStorage.LuuAnhAsync(
                    model.TepAnh,
                    "avatars"
                );

                if (!string.IsNullOrWhiteSpace(anhMoi))
                {
                    _fileStorage.XoaAnh(taiKhoan.AnhDaiDien);
                    taiKhoan.AnhDaiDien = anhMoi;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.TepAnh),
                    ex.Message
                );

                return View(model);
            }

            taiKhoan.HoTen = model.HoTen;
            taiKhoan.SoDienThoai = model.SoDienThoai;
            taiKhoan.DiaChi = model.DiaChi;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString(
                "HoTen",
                taiKhoan.HoTen
            );

            TempData["ThanhCong"] = "Cập nhật hồ sơ thành công.";
            return RedirectToAction(nameof(HoSo));
        }

        [HttpGet]
        public IActionResult DoiMatKhau()
        {
            var check = YeuCauDangNhap();
            return check ?? View(new DoiMatKhauViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel model)
        {
            var check = YeuCauDangNhap();

            if (check != null)
            {
                return check;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var taiKhoan = await _context.TaiKhoans
                .FindAsync(TaiKhoanId!.Value);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            if (taiKhoan.MatKhau != model.MatKhauCu)
            {
                ModelState.AddModelError(
                    nameof(model.MatKhauCu),
                    "Mật khẩu hiện tại không chính xác."
                );

                return View(model);
            }

            taiKhoan.MatKhau = model.MatKhauMoi;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
            return RedirectToAction(nameof(HoSo));
        }
    }
}
