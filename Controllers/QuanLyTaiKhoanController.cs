using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyTaiKhoanController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyTaiKhoanController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? tuKhoa,
            int? vaiTro
        )
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var query = _context.TaiKhoans.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.TenDangNhap,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.HoTen,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{key}%"
                    ) ||
                    x.Email.Contains(key) ||
                    x.SoDienThoai.Contains(key)
                );
            }

            if (vaiTro.HasValue)
            {
                query = query.Where(x => x.VaiTro == vaiTro.Value);
            }

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.VaiTro = vaiTro;

            var taiKhoans = await query
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();

            return View(taiKhoans);
        }

        [HttpGet]
        public IActionResult Them()
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            return check ?? View(new TaoTaiKhoanNhanVienViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(
            TaoTaiKhoanNhanVienViewModel model
        )
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            model.HoTen = (model.HoTen ?? string.Empty).Trim();
            model.TenDangNhap = (model.TenDangNhap ?? string.Empty).Trim().ToLower();
            model.Email = (model.Email ?? string.Empty).Trim().ToLower();
            model.SoDienThoai = (model.SoDienThoai ?? string.Empty).Trim();
            model.DiaChi = (model.DiaChi ?? string.Empty).Trim();

            if (model.VaiTro != VaiTro.NhanVien &&
                model.VaiTro != VaiTro.QuanTriVien)
            {
                ModelState.AddModelError(
                    nameof(model.VaiTro),
                    "Chỉ được tạo tài khoản nhân viên hoặc quản trị viên."
                );
            }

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

            var taiKhoan = new TaiKhoan
            {
                HoTen = model.HoTen,
                TenDangNhap = model.TenDangNhap,
                Email = model.Email,
                SoDienThoai = model.SoDienThoai,
                DiaChi = model.DiaChi,
                MatKhau = model.MatKhau,
                VaiTro = model.VaiTro,
                HoatDong = true
            };

            _context.TaiKhoans.Add(taiKhoan);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Tạo tài khoản mới thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KhoaMo(int id)
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            if (id == TaiKhoanId)
            {
                TempData["Loi"] = "Bạn không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(id);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            taiKhoan.HoatDong = !taiKhoan.HoatDong;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = taiKhoan.HoatDong
                ? "Đã mở khóa tài khoản."
                : "Đã khóa tài khoản.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiVaiTro(
            int id,
            int vaiTro
        )
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            int[] vaiTroHopLe =
            {
                VaiTro.KhachHang,
                VaiTro.NhanVien,
                VaiTro.QuanTriVien
            };

            if (!vaiTroHopLe.Contains(vaiTro))
            {
                TempData["Loi"] = "Vai trò không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            if (id == TaiKhoanId && vaiTro != VaiTro.QuanTriVien)
            {
                TempData["Loi"] =
                    "Bạn không thể tự bỏ quyền quản trị viên của tài khoản đang đăng nhập.";

                return RedirectToAction(nameof(Index));
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(id);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            taiKhoan.VaiTro = vaiTro;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đổi vai trò tài khoản thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiMatKhau(int id)
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(id);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            taiKhoan.MatKhau = "123456";
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] =
                "Đã đặt lại mật khẩu của tài khoản về 123456.";

            return RedirectToAction(nameof(Index));
        }
    }
}
