using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.Services;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanLySanPhamController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileStorage;

        public QuanLySanPhamController(
            ApplicationDbContext context,
            IFileStorageService fileStorage
        )
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var query = _context.SanPhams
                .Include(x => x.DanhMuc)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(x.TenSanPham, "Vietnamese_CI_AI"),
                        $"%{key}%"
                    )
                );
            }

            ViewBag.TuKhoa = tuKhoa;

            return View(await query
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Them()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            await NapDanhMucAsync(null);
            return View(new SanPhamFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(SanPhamFormViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            model.MaSanPham = (model.MaSanPham ?? string.Empty).Trim().ToUpper();

            if (await _context.SanPhams.AnyAsync(x => x.MaSanPham == model.MaSanPham))
            {
                ModelState.AddModelError(nameof(model.MaSanPham), "Mã sản phẩm đã tồn tại.");
            }

            if (model.TepAnhs.Count > 8)
            {
                ModelState.AddModelError(nameof(model.TepAnhs), "Mỗi sản phẩm được tải tối đa 8 ảnh.");
            }

            if (!ModelState.IsValid)
            {
                await NapDanhMucAsync(model.DanhMucId);
                return View(model);
            }

            List<string> hinhAnhs;

            try
            {
                hinhAnhs = await LuuDanhSachAnhAsync(model.TepAnhs);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.TepAnhs), ex.Message);
                await NapDanhMucAsync(model.DanhMucId);
                return View(model);
            }

            if (!hinhAnhs.Any())
            {
                hinhAnhs.Add("/images/product-default.svg");
            }

            _context.SanPhams.Add(new SanPham
            {
                MaSanPham = model.MaSanPham,
                TenSanPham = model.TenSanPham.Trim(),
                MoTa = model.MoTa?.Trim(),
                MoTaChiTiet = model.MoTaChiTiet?.Trim(),
                Gia = model.Gia,
                GiaCu = model.GiaCu,
                SoLuongTon = model.SoLuongTon,
                TonToiThieu = model.TonToiThieu,
                DanhMucId = model.DanhMucId,
                HinhAnh = string.Join("|", hinhAnhs),
                NoiBat = model.NoiBat,
                DangKinhDoanh = model.DangKinhDoanh
            });

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Thêm sản phẩm thành công.";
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

            var sanPham = await _context.SanPhams.FindAsync(id);

            if (sanPham == null)
            {
                return NotFound();
            }

            await NapDanhMucAsync(sanPham.DanhMucId);

            return View(new SanPhamFormViewModel
            {
                SanPhamId = sanPham.SanPhamId,
                MaSanPham = sanPham.MaSanPham,
                TenSanPham = sanPham.TenSanPham,
                MoTa = sanPham.MoTa,
                MoTaChiTiet = sanPham.MoTaChiTiet,
                Gia = sanPham.Gia,
                GiaCu = sanPham.GiaCu,
                SoLuongTon = sanPham.SoLuongTon,
                TonToiThieu = sanPham.TonToiThieu,
                DanhMucId = sanPham.DanhMucId,
                HinhAnhHienTai = sanPham.HinhAnh,
                NoiBat = sanPham.NoiBat,
                DangKinhDoanh = sanPham.DangKinhDoanh
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, SanPhamFormViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            if (id != model.SanPhamId)
            {
                return BadRequest();
            }

            model.MaSanPham = (model.MaSanPham ?? string.Empty).Trim().ToUpper();

            if (await _context.SanPhams.AnyAsync(x =>
                x.MaSanPham == model.MaSanPham &&
                x.SanPhamId != id
            ))
            {
                ModelState.AddModelError(nameof(model.MaSanPham), "Mã sản phẩm đã tồn tại.");
            }

            if (model.TepAnhs.Count > 8)
            {
                ModelState.AddModelError(nameof(model.TepAnhs), "Mỗi sản phẩm được tải tối đa 8 ảnh.");
            }

            if (!ModelState.IsValid)
            {
                await NapDanhMucAsync(model.DanhMucId);
                return View(model);
            }

            var sanPham = await _context.SanPhams.FindAsync(id);

            if (sanPham == null)
            {
                return NotFound();
            }

            if (model.TepAnhs.Any(x => x.Length > 0))
            {
                try
                {
                    List<string> anhMoi = await LuuDanhSachAnhAsync(model.TepAnhs);

                    foreach (string anhCu in sanPham.DanhSachHinhAnh)
                    {
                        _fileStorage.XoaAnh(anhCu);
                    }

                    sanPham.HinhAnh = string.Join("|", anhMoi);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(model.TepAnhs), ex.Message);
                    await NapDanhMucAsync(model.DanhMucId);
                    return View(model);
                }
            }

            sanPham.MaSanPham = model.MaSanPham;
            sanPham.TenSanPham = model.TenSanPham.Trim();
            sanPham.MoTa = model.MoTa?.Trim();
            sanPham.MoTaChiTiet = model.MoTaChiTiet?.Trim();
            sanPham.Gia = model.Gia;
            sanPham.GiaCu = model.GiaCu;
            sanPham.SoLuongTon = model.SoLuongTon;
            sanPham.TonToiThieu = model.TonToiThieu;
            sanPham.DanhMucId = model.DanhMucId;
            sanPham.NoiBat = model.NoiBat;
            sanPham.DangKinhDoanh = model.DangKinhDoanh;

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật sản phẩm thành công.";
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

            var sanPham = await _context.SanPhams.FindAsync(id);

            if (sanPham != null)
            {
                sanPham.DangKinhDoanh = false;
                await _context.SaveChangesAsync();

                TempData["ThanhCong"] = "Đã ngừng kinh doanh sản phẩm. Lịch sử đơn hàng vẫn được giữ nguyên.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<string>> LuuDanhSachAnhAsync(IEnumerable<IFormFile> tepAnhs)
        {
            var ketQua = new List<string>();

            foreach (var tepAnh in tepAnhs.Where(x => x.Length > 0))
            {
                string? duongDan = await _fileStorage.LuuAnhAsync(tepAnh, "products");

                if (!string.IsNullOrWhiteSpace(duongDan))
                {
                    ketQua.Add(duongDan);
                }
            }

            return ketQua;
        }

        private async Task NapDanhMucAsync(int? selected)
        {
            ViewBag.DanhMucId = new SelectList(
                await _context.DanhMucs
                    .Where(x => x.HienThi)
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync(),
                "DanhMucId",
                "TenDanhMuc",
                selected
            );
        }
    }
}
