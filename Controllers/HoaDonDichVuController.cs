using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class HoaDonDichVuController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public HoaDonDichVuController(
            ApplicationDbContext context,
            IConfiguration configuration
        )
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            ViewBag.HoaDonHomNay = await _context.HoaDonDichVus.CountAsync(x =>
                x.NgayTao.Date == DateTime.Today
            );

            ViewBag.DaThanhToan = await _context.HoaDonDichVus.CountAsync(x =>
                x.TrangThai == TrangThaiThanhToan.DaThanhToan
            );

            ViewBag.ChoThanhToan = await _context.LichHens.CountAsync(x =>
                x.TrangThai == TrangThaiLichHen.HoanThanh &&
                x.HoaDonDichVu == null
            );

            ViewBag.DoanhThu = await _context.HoaDonDichVus
                .Where(x => x.TrangThai == TrangThaiThanhToan.DaThanhToan)
                .SumAsync(x => (decimal?)x.TongTien) ?? 0;

            ViewBag.LichHenId = new SelectList(
                await _context.LichHens
                    .Include(x => x.ThuCung)
                    .Include(x => x.KhachHang)
                    .Where(x =>
                        x.TrangThai == TrangThaiLichHen.HoanThanh &&
                        x.HoaDonDichVu == null
                    )
                    .Select(x => new
                    {
                        x.LichHenId,
                        Ten = x.MaLichHen + " - " +
                              x.ThuCung!.TenThuCung + " - " +
                              x.KhachHang!.HoTen
                    })
                    .ToListAsync(),
                "LichHenId",
                "Ten"
            );

            ViewBag.HoaDons = await _context.HoaDonDichVus
                .Include(x => x.LichHen)
                .ThenInclude(x => x!.KhachHang)
                .OrderByDescending(x => x.NgayTao)
                .Take(20)
                .ToListAsync();

            return View(new HoaDonDichVuViewModel());
        }

        public async Task<IActionResult> LichSu()
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var hoaDons = await _context.HoaDonDichVus
                .Include(x => x.LichHen)
                .ThenInclude(x => x!.ThuCung)
                .Include(x => x.ChiTietHoaDonDichVus)
                .ThenInclude(x => x.DichVu)
                .Where(x => x.LichHen!.TaiKhoanId == TaiKhoanId!.Value)
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();

            return View(hoaDons);
        }

        [HttpGet]
        public async Task<IActionResult> LayThongTinLich(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var lich = await _context.LichHens
                .Include(x => x.KhachHang)
                .Include(x => x.ThuCung)
                .Include(x => x.NhanVienPhuTrach)
                .Include(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .FirstOrDefaultAsync(x => x.LichHenId == id);

            if (lich == null)
            {
                return NotFound();
            }

            decimal tongTien = TinhTongTienDichVu(lich);

            return Json(new
            {
                khachHang = lich.KhachHang?.HoTen,
                thuCung = lich.ThuCung?.TenThuCung,
                dichVu = string.Join(", ", lich.ChiTietLichHens.Select(x => x.DichVu!.TenDichVu)),
                nhanVien = lich.NhanVienPhuTrach?.HoTen ?? "Chưa phân công",
                donGia = tongTien
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tao(HoaDonDichVuViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            if (model.PhuongThucThanhToan != PhuongThucThanhToan.TienMat &&
                model.PhuongThucThanhToan != PhuongThucThanhToan.ChuyenKhoan)
            {
                TempData["Loi"] = "Phương thức thanh toán không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var lich = await _context.LichHens
                .Include(x => x.ThuCung)
                .Include(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .FirstOrDefaultAsync(x =>
                    x.LichHenId == model.LichHenId &&
                    x.TrangThai == TrangThaiLichHen.HoanThanh &&
                    x.HoaDonDichVu == null
                );

            if (lich == null)
            {
                TempData["Loi"] = "Lịch chăm sóc không hợp lệ hoặc đã có hóa đơn.";
                return RedirectToAction(nameof(Index));
            }

            decimal tamTinh = TinhTongTienDichVu(lich);
            decimal tongTien = Math.Max(0, tamTinh - model.GiamGia);

            if (model.PhuongThucThanhToan == PhuongThucThanhToan.TienMat &&
                model.SoTienKhachTra < tongTien)
            {
                TempData["Loi"] = "Số tiền khách trả chưa đủ.";
                return RedirectToAction(nameof(Index));
            }

            bool laChuyenKhoan = model.PhuongThucThanhToan == PhuongThucThanhToan.ChuyenKhoan;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var hoaDon = new HoaDonDichVu
                {
                    MaHoaDon = TaoMa("HDDV"),
                    LichHenId = lich.LichHenId,
                    NhanVienId = TaiKhoanId!.Value,
                    PhuongThucThanhToan = model.PhuongThucThanhToan,
                    TrangThai = laChuyenKhoan
                        ? TrangThaiThanhToan.ChoXacNhanChuyenKhoan
                        : TrangThaiThanhToan.DaThanhToan,
                    TamTinh = tamTinh,
                    GiamGia = model.GiamGia,
                    TongTien = tongTien,
                    SoTienKhachTra = laChuyenKhoan ? 0 : model.SoTienKhachTra,
                    TienThua = laChuyenKhoan
                        ? 0
                        : Math.Max(0, model.SoTienKhachTra - tongTien)
                };

                _context.HoaDonDichVus.Add(hoaDon);
                await _context.SaveChangesAsync();

                foreach (var chiTietLich in lich.ChiTietLichHens)
                {
                    decimal donGia = TinhGiaTheoCanNang(
                        chiTietLich.DichVu!,
                        lich.ThuCung?.CanNang ?? 0
                    );

                    _context.ChiTietHoaDonDichVus.Add(new ChiTietHoaDonDichVu
                    {
                        HoaDonDichVuId = hoaDon.HoaDonDichVuId,
                        DichVuId = chiTietLich.DichVuId,
                        SoLuong = 1,
                        DonGia = donGia,
                        GiamGia = 0,
                        ThanhTien = donGia
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(
                    nameof(ChiTiet),
                    new { id = hoaDon.HoaDonDichVuId }
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Loi"] = "Không thể tạo hóa đơn dịch vụ.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanThanhToan(int id)
        {
            var check = YeuCauVaiTro(VaiTro.NhanVien, VaiTro.QuanTriVien);

            if (check != null)
            {
                return check;
            }

            var hoaDon = await _context.HoaDonDichVus.FindAsync(id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            hoaDon.TrangThai = TrangThaiThanhToan.DaThanhToan;
            hoaDon.SoTienKhachTra = hoaDon.TongTien;
            hoaDon.TienThua = 0;

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đã xác nhận thanh toán dịch vụ.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var check = YeuCauDangNhap();

            if (check != null)
            {
                return check;
            }

            var hoaDon = await _context.HoaDonDichVus
                .Include(x => x.NhanVien)
                .Include(x => x.LichHen)
                .ThenInclude(x => x!.KhachHang)
                .Include(x => x.LichHen)
                .ThenInclude(x => x!.ThuCung)
                .Include(x => x.ChiTietHoaDonDichVus)
                .ThenInclude(x => x.DichVu)
                .FirstOrDefaultAsync(x => x.HoaDonDichVuId == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            bool laChuHoaDon = hoaDon.LichHen?.TaiKhoanId == TaiKhoanId;
            bool laNhanVien = VaiTroHienTai == VaiTro.NhanVien ||
                              VaiTroHienTai == VaiTro.QuanTriVien;

            if (!laChuHoaDon && !laNhanVien)
            {
                return Forbid();
            }

            ViewBag.BankName = _configuration["StoreSettings:BankName"];
            ViewBag.BankAccount = _configuration["StoreSettings:BankAccount"];
            ViewBag.BankOwner = _configuration["StoreSettings:BankOwner"];
            ViewBag.QrUrl = TaoDuongDanQr(hoaDon.TongTien, hoaDon.MaHoaDon);

            return View(hoaDon);
        }

        private decimal TinhTongTienDichVu(LichHen lich)
        {
            decimal canNang = lich.ThuCung?.CanNang ?? 0;

            return lich.ChiTietLichHens.Sum(x =>
                TinhGiaTheoCanNang(x.DichVu!, canNang)
            );
        }

        private static decimal TinhGiaTheoCanNang(DichVu dichVu, decimal canNang)
        {
            if (canNang < 5)
            {
                return dichVu.GiaDuoi5Kg;
            }

            if (canNang <= 10)
            {
                return dichVu.GiaTu5Den10Kg;
            }

            return dichVu.GiaTren10Kg;
        }

        private string TaoDuongDanQr(decimal soTien, string noiDung)
        {
            string maNganHang = _configuration["StoreSettings:BankCode"] ?? "VCB";
            string soTaiKhoan = _configuration["StoreSettings:BankAccount"] ?? string.Empty;
            string chuTaiKhoan = _configuration["StoreSettings:BankOwner"] ?? string.Empty;

            long soTienNguyen = decimal.ToInt64(decimal.Round(soTien, 0));

            return $"https://img.vietqr.io/image/{maNganHang}-{soTaiKhoan}-compact2.png" +
                   $"?amount={soTienNguyen}" +
                   $"&addInfo={Uri.EscapeDataString(noiDung)}" +
                   $"&accountName={Uri.EscapeDataString(chuTaiKhoan)}";
        }
    }
}
