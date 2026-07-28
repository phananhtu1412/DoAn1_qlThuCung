using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLyDichVuController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanLyDichVuController(ApplicationDbContext context)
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
            return View(await _context.DichVus.OrderBy(x => x.TenDichVu).ToListAsync());
        }

        [HttpGet]
        public IActionResult Them()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            return check ?? View(new DichVu());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(DichVu model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            model.MaDichVu = (model.MaDichVu ?? string.Empty).Trim().ToUpper();
            if (await _context.DichVus.AnyAsync(x => x.MaDichVu == model.MaDichVu))
            {
                ModelState.AddModelError(nameof(model.MaDichVu), "Mã dịch vụ đã tồn tại.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DichVus.Add(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Thêm dịch vụ thành công.";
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
            var model = await _context.DichVus.FindAsync(id);
            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, DichVu model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }
            if (id != model.DichVuId)
            {
                return BadRequest();
            }

            model.MaDichVu = (model.MaDichVu ?? string.Empty).Trim().ToUpper();
            if (await _context.DichVus.AnyAsync(x => x.MaDichVu == model.MaDichVu && x.DichVuId != id))
            {
                ModelState.AddModelError(nameof(model.MaDichVu), "Mã dịch vụ đã tồn tại.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DichVus.Update(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật dịch vụ thành công.";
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
            var model = await _context.DichVus.FindAsync(id);
            if (model != null)
            {
                model.HoatDong = false;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
