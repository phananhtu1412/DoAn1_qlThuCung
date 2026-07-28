using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyDanhMucController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyDanhMucController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            return View(
                await _context.DanhMucs
                    .Include(x => x.SanPhams)
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync()
            );
        }

        [HttpGet]
        public IActionResult Them()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            return check ?? View(new DanhMuc());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(DanhMuc model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            model.TenDanhMuc = (model.TenDanhMuc ?? string.Empty).Trim();

            if (await _context.DanhMucs.AnyAsync(x => x.TenDanhMuc == model.TenDanhMuc))
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DanhMucs.Add(model);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Thêm danh mục thành công.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sua(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var model = await _context.DanhMucs.FindAsync(id);

            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, DanhMuc model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            if (id != model.DanhMucId)
            {
                return BadRequest();
            }

            model.TenDanhMuc = (model.TenDanhMuc ?? string.Empty).Trim();

            if (await _context.DanhMucs.AnyAsync(x =>
                x.TenDanhMuc == model.TenDanhMuc &&
                x.DanhMucId != id
            ))
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DanhMucs.Update(model);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật danh mục thành công.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var model = await _context.DanhMucs.FindAsync(id);

            if (model != null)
            {
                model.HienThi = false;
                await _context.SaveChangesAsync();
            }

            TempData["ThanhCong"] = "Đã xóa danh mục khỏi danh sách hiển thị.";

            return RedirectToAction(nameof(Index));
        }
    }
}
