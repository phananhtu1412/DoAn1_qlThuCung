using DoAn1_QLThuCung.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoAn1_QLThuCung.Controllers
{
    public abstract class BaseController : Controller
    {
        protected int? TaiKhoanId => HttpContext.Session.GetInt32("TaiKhoanId");

        protected int VaiTroHienTai => HttpContext.Session.GetInt32("VaiTro") ?? 0;

        protected string HoTenHienTai => HttpContext.Session.GetString("HoTen") ?? string.Empty;

        protected IActionResult? YeuCauDangNhap()
        {
            if (!TaiKhoanId.HasValue)
            {
                return RedirectToAction(
                    "DangNhap",
                    "TaiKhoan",
                    new { returnUrl = Request.Path + Request.QueryString }
                );
            }

            return null;
        }

        protected IActionResult? YeuCauVaiTro(params int[] vaiTros)
        {
            var dangNhap = YeuCauDangNhap();

            if (dangNhap != null)
            {
                return dangNhap;
            }

            if (!vaiTros.Contains(VaiTroHienTai))
            {
                TempData["Loi"] = "Bạn không có quyền truy cập chức năng này.";
                return RedirectToAction("Index", "Home");
            }

            return null;
        }

        protected static string TaoMa(string tienTo)
        {
            return $"{tienTo}{DateTime.Now:yyyyMMddHHmmssfff}";
        }
    }
}
