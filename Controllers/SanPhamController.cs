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
    decimal? giaDen,
    int trang = 1
)
        {
            const int soSanPhamMoiTrang = 12;

            if (trang < 1)
            {
                trang = 1;
            }

            var query = _context.SanPhams
                .Include(x => x.DanhMuc)
                .Where(x => x.DangKinhDoanh)
                .AsQueryable();

            // Tìm kiếm không dấu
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

            // Lọc theo danh mục
            if (danhMucId.HasValue)
            {
                query = query.Where(x =>
                    x.DanhMucId == danhMucId.Value
                );
            }

            // Lọc giá từ
            if (giaTu.HasValue)
            {
                query = query.Where(x =>
                    x.Gia >= giaTu.Value
                );
            }

            // Lọc giá đến
            if (giaDen.HasValue)
            {
                query = query.Where(x =>
                    x.Gia < giaDen.Value
                );
            }

            // Đếm tổng sản phẩm sau khi đã lọc
            int tongSanPham = await query.CountAsync();

            int tongTrang = (int)Math.Ceiling(
                tongSanPham / (double)soSanPhamMoiTrang
            );

            // Nếu người dùng nhập số trang lớn hơn tổng trang
            if (tongTrang > 0 && trang > tongTrang)
            {
                trang = tongTrang;
            }

            // Sắp xếp sản phẩm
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
                                    TrangThaiDon.DaHoanThanh
                            )
                            .Sum(ct => (int?)ct.SoLuong) ?? 0
                    );
                    break;

                default:
                    query = query.OrderByDescending(x =>
                        x.NgayTao
                    );
                    break;
            }

            // Chỉ lấy 12 sản phẩm của trang hiện tại
            var sanPhams = await query
                .Skip((trang - 1) * soSanPhamMoiTrang)
                .Take(soSanPhamMoiTrang)
                .ToListAsync();

            var ids = sanPhams
                .Select(x => x.SanPhamId)
                .ToList();

            var daBan = new Dictionary<int, int>();

            if (ids.Count > 0)
            {
                daBan = await _context.ChiTietDonHangs
                    .Where(x =>
                        ids.Contains(x.SanPhamId) &&
                        x.DonHang != null &&
                        x.DonHang.TrangThaiDonHang ==
                            TrangThaiDon.DaHoanThanh
                    )
                    .GroupBy(x => x.SanPhamId)
                    .Select(g => new
                    {
                        SanPhamId = g.Key,
                        SoLuong = g.Sum(x => x.SoLuong)
                    })
                    .ToDictionaryAsync(
                        x => x.SanPhamId,
                        x => x.SoLuong
                    );
            }

            var model = new SanPhamDanhSachViewModel
            {
                SanPhams = sanPhams,

                DanhMucs = await _context.DanhMucs
                    .Where(x => x.HienThi)
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync(),

                SoLuongDaBan = daBan,

                TuKhoa = tuKhoa,
                SapXep = sapXep,
                DanhMucId = danhMucId,
                GiaTu = giaTu,
                GiaDen = giaDen,

                TrangHienTai = trang,
                TongTrang = tongTrang,
                TongSanPham = tongSanPham,
                SoSanPhamMoiTrang = soSanPhamMoiTrang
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