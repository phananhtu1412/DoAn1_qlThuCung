using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class ThanhToanController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ThanhToanController(
            ApplicationDbContext context,
            IConfiguration configuration
        )
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(TaiKhoanId!.Value);
            var gioHang = await LayGioHangAsync();

            if (gioHang == null || !gioHang.ChiTietGioHangs.Any())
            {
                TempData["Loi"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang");
            }

            decimal tamTinh = gioHang.ChiTietGioHangs.Sum(x =>
                x.SanPham!.Gia * x.SoLuong
            );

            var model = new ThanhToanViewModel
            {
                HoTen = taiKhoan?.HoTen ?? string.Empty,
                Email = taiKhoan?.Email ?? string.Empty,
                SoDienThoai = taiKhoan?.SoDienThoai ?? string.Empty,
                DiaChiChiTiet = taiKhoan?.DiaChi ?? string.Empty,
                TamTinh = tamTinh
            };

            NapThongTinView(gioHang, tamTinh, "THANHTOAN CUTEPETS");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatHang(ThanhToanViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var gioHang = await LayGioHangAsync();

            if (gioHang == null || !gioHang.ChiTietGioHangs.Any())
            {
                ModelState.AddModelError(string.Empty, "Giỏ hàng đang trống.");
            }

            if (model.PhuongThucThanhToan != PhuongThucThanhToan.KhiNhanHang &&
                model.PhuongThucThanhToan != PhuongThucThanhToan.ChuyenKhoan)
            {
                ModelState.AddModelError(
                    nameof(model.PhuongThucThanhToan),
                    "Phương thức thanh toán không hợp lệ."
                );
            }

            if (gioHang != null)
            {
                foreach (var item in gioHang.ChiTietGioHangs)
                {
                    if (item.SanPham == null || !item.SanPham.DangKinhDoanh)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "Có sản phẩm không còn kinh doanh trong giỏ hàng."
                        );
                        continue;
                    }

                    if (item.SoLuong > item.SanPham.SoLuongTon)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            $"Sản phẩm {item.SanPham.TenSanPham} chỉ còn {item.SanPham.SoLuongTon} sản phẩm."
                        );
                    }
                }
            }

            decimal tamTinh = gioHang?.ChiTietGioHangs.Sum(x =>
                x.SanPham!.Gia * x.SoLuong
            ) ?? 0;

            if (!ModelState.IsValid)
            {
                model.TamTinh = tamTinh;

                if (gioHang != null)
                {
                    NapThongTinView(gioHang, tamTinh, "THANHTOAN CUTEPETS");
                }

                return View("Index", model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var donHang = new DonHang
                {
                    MaDonHang = TaoMa("DH"),
                    TaiKhoanId = TaiKhoanId!.Value,
                    HoTen = model.HoTen.Trim(),
                    Email = model.Email.Trim().ToLower(),
                    SoDienThoai = model.SoDienThoai.Trim(),
                    TinhThanh = model.TinhThanh.Trim(),
                    QuanHuyen = model.QuanHuyen.Trim(),
                    PhuongXa = model.PhuongXa.Trim(),
                    DiaChiChiTiet = model.DiaChiChiTiet.Trim(),
                    GhiChu = model.GhiChu?.Trim(),
                    PhuongThucThanhToan = model.PhuongThucThanhToan,
                    TrangThaiThanhToan = model.PhuongThucThanhToan == PhuongThucThanhToan.KhiNhanHang
                        ? TrangThaiThanhToan.ChuaThanhToan
                        : TrangThaiThanhToan.ChoXacNhanChuyenKhoan,
                    TrangThaiDonHang = TrangThaiDon.ChoXacNhan,
                    TamTinh = tamTinh,
                    TongTien = tamTinh
                };

                _context.DonHangs.Add(donHang);
                await _context.SaveChangesAsync();

                foreach (var item in gioHang!.ChiTietGioHangs)
                {
                    var sanPham = item.SanPham!;

                    _context.ChiTietDonHangs.Add(new ChiTietDonHang
                    {
                        DonHangId = donHang.DonHangId,
                        SanPhamId = sanPham.SanPhamId,
                        SoLuong = item.SoLuong,
                        DonGia = sanPham.Gia,
                        ThanhTien = sanPham.Gia * item.SoLuong
                    });

                    sanPham.SoLuongTon -= item.SoLuong;
                }

                _context.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(
                    nameof(ThanhCong),
                    new { id = donHang.DonHangId }
                );
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Đã xảy ra lỗi khi tạo đơn hàng. Vui lòng thử lại."
                );

                model.TamTinh = tamTinh;
                NapThongTinView(gioHang!, tamTinh, "THANHTOAN CUTEPETS");

                return View("Index", model);
            }
        }

        public async Task<IActionResult> ThanhCong(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var donHang = await _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x =>
                    x.DonHangId == id &&
                    x.TaiKhoanId == TaiKhoanId!.Value
                );

            if (donHang == null)
            {
                return NotFound();
            }

            ViewBag.BankName = _configuration["StoreSettings:BankName"];
            ViewBag.BankAccount = _configuration["StoreSettings:BankAccount"];
            ViewBag.BankOwner = _configuration["StoreSettings:BankOwner"];
            ViewBag.QrUrl = TaoDuongDanQr(donHang.TongTien, donHang.MaDonHang);

            return View(donHang);
        }

        private Task<GioHang?> LayGioHangAsync()
        {
            return _context.GioHangs
                .Include(x => x.ChiTietGioHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.TaiKhoanId == TaiKhoanId!.Value);
        }

        private void NapThongTinView(
            GioHang gioHang,
            decimal tongTien,
            string noiDungChuyenKhoan
        )
        {
            ViewBag.ChiTiet = gioHang.ChiTietGioHangs;
            ViewBag.BankName = _configuration["StoreSettings:BankName"];
            ViewBag.BankAccount = _configuration["StoreSettings:BankAccount"];
            ViewBag.BankOwner = _configuration["StoreSettings:BankOwner"];
            ViewBag.QrUrl = TaoDuongDanQr(tongTien, noiDungChuyenKhoan);
        }

        private string TaoDuongDanQr(decimal soTien, string noiDung)
        {
            string maNganHang = _configuration["StoreSettings:BankCode"] ?? "VCB";
            string soTaiKhoan = _configuration["StoreSettings:BankAccount"] ?? string.Empty;
            string chuTaiKhoan = _configuration["StoreSettings:BankOwner"] ?? string.Empty;

            string noiDungMaHoa = Uri.EscapeDataString(noiDung);
            string chuTaiKhoanMaHoa = Uri.EscapeDataString(chuTaiKhoan);
            long soTienNguyen = decimal.ToInt64(decimal.Round(soTien, 0));

            return $"https://img.vietqr.io/image/{maNganHang}-{soTaiKhoan}-compact2.png" +
                   $"?amount={soTienNguyen}" +
                   $"&addInfo={noiDungMaHoa}" +
                   $"&accountName={chuTaiKhoanMaHoa}";
        }
    }
}
