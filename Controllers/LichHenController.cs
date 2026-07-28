using DoAn1_QLThuCung.Data;
using DoAn1_QLThuCung.Models;
using DoAn1_QLThuCung.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class LichHenController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public LichHenController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var query = _context.LichHens
                .Include(x => x.ThuCung)
                .Include(x => x.NhanVienPhuTrach)
                .Include(x => x.ChiTietLichHens)
                .ThenInclude(x => x.DichVu)
                .Include(x => x.HoaDonDichVu)
                .AsQueryable();

            query = query.Where(x =>
                x.TaiKhoanId == TaiKhoanId!.Value
            );

            var lichHens = await query
                .OrderByDescending(x => x.ThoiGianHen)
                .ToListAsync();

            return View(lichHens);
        }

        [HttpGet]
        public async Task<IActionResult> DatLich(int? dichVuId, int? thuCungId)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            await NapDanhSachAsync(thuCungId);

            var model = new DatLichViewModel
            {
                ThuCungId = thuCungId ?? 0,
                ThoiGianHen = DateTime.Now.Date.AddDays(1).AddHours(9)
            };

            if (dichVuId.HasValue)
            {
                model.DichVuIds.Add(dichVuId.Value);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLich(DatLichViewModel model)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            model.DichVuIds = model.DichVuIds
                .Distinct()
                .ToList();

            bool thuCungHopLe = await _context.ThuCungs.AnyAsync(x =>
                x.ThuCungId == model.ThuCungId &&
                x.TaiKhoanId == TaiKhoanId!.Value &&
                x.DangTheoDoi
            );

            if (!thuCungHopLe)
            {
                ModelState.AddModelError(nameof(model.ThuCungId), "Thú cưng không hợp lệ.");
            }

            if (!model.DichVuIds.Any())
            {
                ModelState.AddModelError(nameof(model.DichVuIds), "Vui lòng chọn ít nhất một dịch vụ chăm sóc.");
            }
            else
            {
                int soDichVuHopLe = await _context.DichVus.CountAsync(x =>
                    model.DichVuIds.Contains(x.DichVuId) &&
                    x.HoatDong
                );

                if (soDichVuHopLe != model.DichVuIds.Count)
                {
                    ModelState.AddModelError(nameof(model.DichVuIds), "Có dịch vụ không hợp lệ hoặc đã ngừng hoạt động.");
                }
            }

            if (model.ThoiGianHen <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(model.ThoiGianHen), "Thời gian hẹn phải lớn hơn thời gian hiện tại.");
            }

            if (model.ThoiGianHen.Hour < 8 || model.ThoiGianHen.Hour >= 18)
            {
                ModelState.AddModelError(nameof(model.ThoiGianHen), "Cửa hàng chỉ nhận lịch từ 08:00 đến trước 18:00.");
            }

            bool trungLichCuaThuCung = await _context.LichHens.AnyAsync(x =>
                x.ThuCungId == model.ThuCungId &&
                x.ThoiGianHen == model.ThoiGianHen &&
                x.TrangThai != TrangThaiLichHen.DaHuy
            );

            if (trungLichCuaThuCung)
            {
                ModelState.AddModelError(nameof(model.ThoiGianHen), "Thú cưng đã có lịch ở khung giờ này.");
            }

            if (!ModelState.IsValid)
            {
                await NapDanhSachAsync(model.ThuCungId);
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var lichHen = new LichHen
                {
                    MaLichHen = TaoMa("LH"),
                    TaiKhoanId = TaiKhoanId!.Value,
                    ThuCungId = model.ThuCungId,
                    ThoiGianHen = model.ThoiGianHen,
                    GhiChu = model.GhiChu?.Trim(),
                    TrangThai = TrangThaiLichHen.ChoXacNhan
                };

                _context.LichHens.Add(lichHen);
                await _context.SaveChangesAsync();

                foreach (int dichVuId in model.DichVuIds)
                {
                    _context.ChiTietLichHens.Add(new ChiTietLichHen
                    {
                        LichHenId = lichHen.LichHenId,
                        DichVuId = dichVuId
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["ThanhCong"] = "Đặt lịch chăm sóc thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Không thể tạo lịch. Vui lòng thử lại.");
                await NapDanhSachAsync(model.ThuCungId);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(int id)
        {
            var check = YeuCauVaiTro(VaiTro.KhachHang);

            if (check != null)
            {
                return check;
            }

            var lichHen = await _context.LichHens.FirstOrDefaultAsync(x =>
                x.LichHenId == id &&
                x.TaiKhoanId == TaiKhoanId!.Value
            );

            if (lichHen == null)
            {
                return NotFound();
            }

            if (lichHen.TrangThai != TrangThaiLichHen.ChoXacNhan)
            {
                TempData["Loi"] = "Chỉ có thể hủy lịch đang chờ xác nhận.";
                return RedirectToAction(nameof(Index));
            }

            lichHen.TrangThai = TrangThaiLichHen.DaHuy;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đã hủy lịch chăm sóc.";
            return RedirectToAction(nameof(Index));
        }

        private async Task NapDanhSachAsync(int? thuCungId)
        {
            ViewBag.ThuCungId = new SelectList(
                await _context.ThuCungs
                    .Where(x =>
                        x.TaiKhoanId == TaiKhoanId!.Value &&
                        x.DangTheoDoi
                    )
                    .OrderBy(x => x.TenThuCung)
                    .ToListAsync(),
                "ThuCungId",
                "TenThuCung",
                thuCungId
            );

            ViewBag.DichVus = await _context.DichVus
                .Where(x => x.HoatDong)
                .OrderBy(x => x.TenDichVu)
                .ToListAsync();
        }
    }
}
