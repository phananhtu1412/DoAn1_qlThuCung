using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class KhoController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public KhoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? nhaCungCapId, DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            var query = _context.PhieuNhaps
                .Include(x => x.NhaCungCap)
                .Include(x => x.NhanVien)
                .Include(x => x.ChiTietPhieuNhaps)
                .ThenInclude(x => x.SanPham)
                .AsQueryable();

            if (nhaCungCapId.HasValue)
            {
                query = query.Where(x => x.NhaCungCapId == nhaCungCapId.Value);
            }
            if (tuNgay.HasValue)
            {
                query = query.Where(x => x.NgayNhap >= tuNgay.Value.Date);
            }
            if (denNgay.HasValue)
            {
                query = query.Where(x => x.NgayNhap < denNgay.Value.Date.AddDays(1));
            }
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();
                query = query.Where(x => x.MaPhieuNhap.Contains(key) || x.NhaCungCap!.TenNhaCungCap.Contains(key));
            }

            ViewBag.NhaCungCaps = new SelectList(
                await _context.NhaCungCaps
                    .Where(x => x.HoatDong)
                    .ToListAsync(),
                "NhaCungCapId",
                "TenNhaCungCap",
                nhaCungCapId
            );
            ViewBag.TongPhieu = await _context.PhieuNhaps.CountAsync();
            ViewBag.TongVatTu = await _context.ChiTietPhieuNhaps.SumAsync(x => (int?)x.SoLuong) ?? 0;
            ViewBag.SapHet = await _context.SanPhams.CountAsync(x => x.DangKinhDoanh && x.SoLuongTon <= x.TonToiThieu);
            ViewBag.GiaTriTon = await _context.SanPhams.SumAsync(x => (decimal?)(x.SoLuongTon * x.Gia)) ?? 0;
            ViewBag.SanPhamSapHet = await _context.SanPhams
                .Where(x =>
                    x.DangKinhDoanh &&
                    x.SoLuongTon <= x.TonToiThieu
                )
                .OrderBy(x => x.SoLuongTon)
                .Take(8)
                .ToListAsync();
            ViewBag.NhaCungCapThongKe = await _context.NhaCungCaps
                .Select(x => new
                {
                    x.TenNhaCungCap,
                    Tong = x.PhieuNhaps.Sum(p => (decimal?)p.TongTien) ?? 0
                })
                .OrderByDescending(x => x.Tong)
                .Take(6)
                .ToListAsync();

            return View(await query.OrderByDescending(x => x.NgayNhap).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> TaoPhieuNhap()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }
            await NapDanhSachAsync();
            return View(new TaoPhieuNhapViewModel
            {
                ChiTiets = new List<ChiTietNhapViewModel> { new ChiTietNhapViewModel() }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoPhieuNhap(TaoPhieuNhapViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            model.ChiTiets = model.ChiTiets.Where(x => x.SanPhamId > 0 && x.SoLuong > 0).ToList();
            if (!model.ChiTiets.Any())
            {
                ModelState.AddModelError(string.Empty, "Vui lòng nhập ít nhất một sản phẩm.");
            }
            if (!ModelState.IsValid)
            {
                await NapDanhSachAsync();
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var phieu = new PhieuNhap
                {
                    MaPhieuNhap = TaoMa("PN"),
                    NhaCungCapId = model.NhaCungCapId,
                    NhanVienId = TaiKhoanId!.Value,
                    GhiChu = model.GhiChu?.Trim(),
                    TrangThai = "Đã nhập kho",
                    TongTien = model.ChiTiets.Sum(x => x.SoLuong * x.DonGiaNhap)
                };

                _context.PhieuNhaps.Add(phieu);
                await _context.SaveChangesAsync();

                foreach (var item in model.ChiTiets)
                {
                    var sanPham = await _context.SanPhams.FindAsync(item.SanPhamId);
                    if (sanPham == null)
                    {
                        throw new InvalidOperationException("Sản phẩm không tồn tại.");
                    }

                    _context.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                    {
                        PhieuNhapId = phieu.PhieuNhapId,
                        SanPhamId = item.SanPhamId,
                        SoLuong = item.SoLuong,
                        DonGiaNhap = item.DonGiaNhap,
                        ThanhTien = item.SoLuong * item.DonGiaNhap
                    });
                    sanPham.SoLuongTon += item.SoLuong;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                TempData["ThanhCong"] = "Tạo phiếu nhập và cập nhật tồn kho thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Không thể tạo phiếu nhập: " + ex.Message);
                await NapDanhSachAsync();
                return View(model);
            }
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }

            var phieu = await _context.PhieuNhaps
                .Include(x => x.NhaCungCap)
                .Include(x => x.NhanVien)
                .Include(x => x.ChiTietPhieuNhaps)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.PhieuNhapId == id);
            return phieu == null ? NotFound() : View(phieu);
        }

        public async Task<IActionResult> NhaCungCap()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }
            return View(await _context.NhaCungCaps.OrderBy(x => x.TenNhaCungCap).ToListAsync());
        }

        [HttpGet]
        public IActionResult ThemNhaCungCap()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            return check ?? View(new NhaCungCap());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemNhaCungCap(NhaCungCap model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);
            if (check != null)
            {
                return check;
            }
            model.MaNhaCungCap = (model.MaNhaCungCap ?? string.Empty).Trim().ToUpper();
            if (await _context.NhaCungCaps.AnyAsync(x => x.MaNhaCungCap == model.MaNhaCungCap))
            {
                ModelState.AddModelError(nameof(model.MaNhaCungCap), "Mã nhà cung cấp đã tồn tại.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _context.NhaCungCaps.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NhaCungCap));
        }

        private async Task NapDanhSachAsync()
        {
            ViewBag.NhaCungCapId = new SelectList(await _context.NhaCungCaps.Where(x => x.HoatDong).ToListAsync(), "NhaCungCapId", "TenNhaCungCap");
            ViewBag.SanPhams = await _context.SanPhams.Where(x => x.DangKinhDoanh).OrderBy(x => x.TenSanPham).ToListAsync();
        }
    }
}
