using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class BaoCaoController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public BaoCaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
        {
            var check = YeuCauVaiTro(VaiTro.QuanTriVien);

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

            var model = new BaoCaoViewModel
            {
                TuNgay = from,
                DenNgay = to,
                DoanhThuSanPham = await _context.DonHangs
                    .Where(x =>
                        x.TrangThaiDonHang == TrangThaiDon.DaHoanThanh &&
                        x.NgayDat >= from &&
                        x.NgayDat < toExclusive
                    )
                    .SumAsync(x => (decimal?)x.TongTien) ?? 0,
                DoanhThuDichVu = await _context.HoaDonDichVus
                    .Where(x =>
                        x.TrangThai == TrangThaiThanhToan.DaThanhToan &&
                        x.NgayTao >= from &&
                        x.NgayTao < toExclusive
                    )
                    .SumAsync(x => (decimal?)x.TongTien) ?? 0,
                SoDonHang = await _context.DonHangs.CountAsync(x =>
                    x.NgayDat >= from &&
                    x.NgayDat < toExclusive
                ),
                SoLichDichVu = await _context.LichHens.CountAsync(x =>
                    x.ThoiGianHen >= from &&
                    x.ThoiGianHen < toExclusive
                ),
                SoKhachHangMoi = await _context.TaiKhoans.CountAsync(x =>
                    x.VaiTro == VaiTro.KhachHang &&
                    x.NgayTao >= from &&
                    x.NgayTao < toExclusive
                ),
                SoSanPhamSapHet = await _context.SanPhams.CountAsync(x =>
                    x.DangKinhDoanh &&
                    x.SoLuongTon <= x.TonToiThieu
                )
            };

            model.TopSanPhams = await _context.ChiTietDonHangs
                .Where(x =>
                    x.DonHang!.TrangThaiDonHang == TrangThaiDon.DaHoanThanh &&
                    x.DonHang.NgayDat >= from &&
                    x.DonHang.NgayDat < toExclusive
                )
                .GroupBy(x => x.SanPham!.TenSanPham)
                .Select(g => new XepHangViewModel
                {
                    Ten = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(10)
                .ToListAsync();

            model.TopDichVus = await _context.ChiTietHoaDonDichVus
                .Where(x =>
                    x.HoaDonDichVu!.TrangThai == TrangThaiThanhToan.DaThanhToan &&
                    x.HoaDonDichVu.NgayTao >= from &&
                    x.HoaDonDichVu.NgayTao < toExclusive
                )
                .GroupBy(x => x.DichVu!.TenDichVu)
                .Select(g => new XepHangViewModel
                {
                    Ten = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(10)
                .ToListAsync();

            model.ThongKeDanhMucs = await _context.ChiTietDonHangs
                .Where(x =>
                    x.DonHang!.TrangThaiDonHang == TrangThaiDon.DaHoanThanh &&
                    x.DonHang.NgayDat >= from &&
                    x.DonHang.NgayDat < toExclusive
                )
                .GroupBy(x => x.SanPham!.DanhMuc!.TenDanhMuc)
                .Select(g => new ThongKeDanhMucViewModel
                {
                    Ten = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToListAsync();

            return View(model);
        }
    }
}
