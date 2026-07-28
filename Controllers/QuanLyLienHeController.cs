using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyLienHeController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyLienHeController(ApplicationDbContext context)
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

            var query = _context.LienHes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(x => x.TrangThai == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    x.HoTen.Contains(key) ||
                    x.Email.Contains(key) ||
                    x.TieuDe.Contains(key)
                );
            }

            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;

            return View(
                await query
                    .OrderByDescending(x => x.NgayGui)
                    .ToListAsync()
            );
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var lienHe = await _context.LienHes.FindAsync(id);

            return lienHe == null ? NotFound() : View(lienHe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(int id, string trangThai)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var lienHe = await _context.LienHes.FindAsync(id);

            if (lienHe == null)
            {
                return NotFound();
            }

            lienHe.TrangThai = trangThai;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật liên hệ thành công.";

            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
