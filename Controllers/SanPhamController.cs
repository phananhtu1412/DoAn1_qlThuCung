using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SanPhamController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? tuKhoa,
            string? sapXep,
            int? danhMucId,
            decimal? giaTu,
            decimal? giaDen
        )
        {
            var query = _context.SanPhams
                .Include(x => x.DanhMuc)
                .Where(x => x.DangKinhDoanh)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string[] cacTuKhoa = tuKhoa
                    .Trim()
                    .Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries
                    );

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
            }

            if (danhMucId.HasValue)
            {
                query = query.Where(x =>
                    x.DanhMucId == danhMucId.Value);
            }

            if (giaTu.HasValue)
            {
                query = query.Where(x =>
                    x.Gia >= giaTu.Value);
            }

            if (giaDen.HasValue)
            {
                query = query.Where(x =>
                    x.Gia < giaDen.Value);
            }

            switch (sapXep)
            {
                case "gia-tang":
                    query = query.OrderBy(x => x.Gia);
                    break;

                case "gia-giam":
                    query = query.OrderByDescending(x => x.Gia);
                    break;

                case "ban-chay":
                    query = query.OrderByDescending(x =>
                        x.ChiTietDonHangs
                            .Where(ct =>
                                ct.DonHang != null &&
                                ct.DonHang.TrangThaiDonHang ==
                                    TrangThaiDon.DaHoanThanh)
                            .Sum(ct => (int?)ct.SoLuong) ?? 0);
                    break;

                default:
                    query = query.OrderByDescending(x => x.NgayTao);
                    break;
            }

            var sanPhams = await query.ToListAsync();

            var ids = sanPhams
                .Select(x => x.SanPhamId)
                .ToList();

            var daBan = await _context.ChiTietDonHangs
                .Where(x =>
                    ids.Contains(x.SanPhamId) &&
                    x.DonHang!.TrangThaiDonHang ==
                        TrangThaiDon.DaHoanThanh)
                .GroupBy(x => x.SanPhamId)
                .Select(g => new
                {
                    SanPhamId = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong)
                })
                .ToDictionaryAsync(
                    x => x.SanPhamId,
                    x => x.SoLuong);

            var model = new SanPhamDanhSachViewModel
            {
                SanPhams = sanPhams,

                DanhMucs = await _context.DanhMucs
                    .Where(x => x.HienThi)
                    .ToListAsync(),

                SoLuongDaBan = daBan,
                TuKhoa = tuKhoa,
                SapXep = sapXep,
                DanhMucId = danhMucId,
                GiaTu = giaTu,
                GiaDen = giaDen
            };

            return View(model);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var sanPham = await _context.SanPhams
                .Include(x => x.DanhMuc)
                .FirstOrDefaultAsync(x =>
                    x.SanPhamId == id &&
                    x.DangKinhDoanh);

            if (sanPham == null)
            {
                return NotFound();
            }

            ViewBag.DaBan = await _context.ChiTietDonHangs
                .Where(x =>
                    x.SanPhamId == id &&
                    x.DonHang!.TrangThaiDonHang ==
                        TrangThaiDon.DaHoanThanh)
                .SumAsync(x => (int?)x.SoLuong) ?? 0;

            ViewBag.SanPhamLienQuan =
                await _context.SanPhams
                    .Where(x =>
                        x.DangKinhDoanh &&
                        x.DanhMucId == sanPham.DanhMucId &&
                        x.SanPhamId != id)
                    .Take(4)
                    .ToListAsync();

            return View(sanPham);
        }
    }
}