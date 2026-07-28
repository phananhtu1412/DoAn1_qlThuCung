using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class ThanhToanViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[35789][0-9]{8}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và đúng đầu số Việt Nam.")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Tỉnh/Thành phố.")]
        [StringLength(100)]
        [Display(Name = "Tỉnh/Thành phố")]
        public string TinhThanh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Quận/Huyện.")]
        [StringLength(100)]
        [Display(Name = "Quận/Huyện")]
        public string QuanHuyen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Phường/Xã.")]
        [StringLength(100)]
        [Display(Name = "Phường/Xã")]
        public string PhuongXa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết.")]
        [StringLength(255)]
        [Display(Name = "Địa chỉ chi tiết")]
        public string DiaChiChiTiet { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        [Display(Name = "Phương thức thanh toán")]
        public string PhuongThucThanhToan { get; set; } = Models.PhuongThucThanhToan.KhiNhanHang;

        public decimal TamTinh { get; set; }

        public decimal TongTien => TamTinh;
    }
}
