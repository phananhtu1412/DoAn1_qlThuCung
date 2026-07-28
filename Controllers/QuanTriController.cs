using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class QuanTriController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public QuanTriController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            DateTime from = tuNgay?.Date ?? DateTime.Today.AddMonths(-1);
            DateTime to = denNgay?.Date ?? DateTime.Today;

            if (to < from)
            {
                (from, to) = (to, from);
            }

            DateTime toExclusive = to.AddDays(1);

            bool laQuanTriVien = VaiTroHienTai == VaiTro.QuanTriVien;
            decimal doanhThuSanPham = 0;
            decimal doanhThuDichVu = 0;

            if (laQuanTriVien)
            {
                doanhThuSanPham = await _context.DonHangs
                    .Where(x =>
                        x.TrangThaiDonHang == TrangThaiDon.DaHoanThanh &&
                        x.NgayDat >= from &&
                        x.NgayDat < toExclusive
                    )
                    .SumAsync(x => (decimal?)x.TongTien) ?? 0;

                doanhThuDichVu = await _context.HoaDonDichVus
                    .Where(x =>
                        x.TrangThai == TrangThaiThanhToan.DaThanhToan &&
                        x.NgayTao >= from &&
                        x.NgayTao < toExclusive
                    )
                    .SumAsync(x => (decimal?)x.TongTien) ?? 0;
            }

            ViewBag.LaQuanTriVien = laQuanTriVien;
            ViewBag.TuNgay = from;
            ViewBag.DenNgay = to;
            ViewBag.DoanhThuSanPham = doanhThuSanPham;
            ViewBag.DoanhThuDichVu = doanhThuDichVu;
            ViewBag.TongDoanhThu = doanhThuSanPham + doanhThuDichVu;
            ViewBag.LichHen = await _context.LichHens.CountAsync(x =>
                x.ThoiGianHen >= from &&
                x.ThoiGianHen < toExclusive
            );
            ViewBag.DonHang = await _context.DonHangs.CountAsync(x =>
                x.NgayDat >= from &&
                x.NgayDat < toExclusive
            );
            ViewBag.TonKho = await _context.SanPhams.SumAsync(x => x.SoLuongTon);
            ViewBag.SapHetHang = await _context.SanPhams
                .Where(x =>
                    x.DangKinhDoanh &&
                    x.SoLuongTon <= x.TonToiThieu
                )
                .OrderBy(x => x.SoLuongTon)
                .Take(8)
                .ToListAsync();
            ViewBag.DichVus = await _context.DichVus
                .OrderBy(x => x.TenDichVu)
                .Take(8)
                .ToListAsync();

            return View();
        }
    }
}
