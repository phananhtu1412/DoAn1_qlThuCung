using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DanhMucs = await _context.DanhMucs
                .Where(x => x.HienThi)
                .ToListAsync();

            ViewBag.DichVuNoiBat = await _context.DichVus
                .Where(x => x.HoatDong)
                .Take(4)
                .ToListAsync();

            ViewBag.SanPhamNoiBat = await _context.SanPhams
                .Include(x => x.DanhMuc)
                .Where(x => x.DangKinhDoanh && x.NoiBat)
                .Take(8)
                .ToListAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GoiYTimKiem(string? tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return Json(Array.Empty<GoiYTimKiemViewModel>());
            }

            string[] cacTuKhoa = tuKhoa
                .Trim()
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );

            var query = _context.SanPhams
                .Where(x => x.DangKinhDoanh)
                .AsQueryable();

            foreach (string tu in cacTuKhoa)
            {
                string tuCanTim = tu;

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(
                            x.TenSanPham,
                            "Vietnamese_CI_AI"
                        ),
                        $"%{tuCanTim}%"
                    )
                );
            }

            var sanPhams = await query
                .OrderBy(x => x.TenSanPham)
                .Take(10)
                .Select(x => new GoiYTimKiemViewModel
                {
                    Id = x.SanPhamId,
                    Ten = x.TenSanPham,
                    Loai = "Sản phẩm",
                    DuongDan = "/SanPham/ChiTiet/" + x.SanPhamId,
                    HinhAnh = x.HinhAnh
                })
                .ToListAsync();

            foreach (var sanPham in sanPhams)
            {
                sanPham.HinhAnh = sanPham.HinhAnh?
                    .Split('|', StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();
            }

            return Json(sanPhams);
        }

        [HttpGet]
        public IActionResult LienHe()
        {
            return View(new LienHe());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LienHe(LienHe model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.HoTen = (model.HoTen ?? string.Empty).Trim();
            model.Email = (model.Email ?? string.Empty).Trim().ToLower();
            model.TieuDe = (model.TieuDe ?? string.Empty).Trim();
            model.NoiDung = (model.NoiDung ?? string.Empty).Trim();

            _context.LienHes.Add(model);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Gửi liên hệ thành công. Cửa hàng sẽ phản hồi sớm nhất.";
            return RedirectToAction(nameof(LienHe));
        }

        public IActionResult Loi()
        {
            return View();
        }
    }
}
