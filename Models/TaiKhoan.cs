using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.Models
{
    public class TaiKhoan
    {
        [Key]
        public int TaiKhoanId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [StringLength(100, MinimumLength = 6)]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[35789][0-9]{8}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và đúng đầu số Việt Nam.")]
        [StringLength(10)]
        public string SoDienThoai { get; set; } = string.Empty;

        [StringLength(255)]
        public string? DiaChi { get; set; }

        [StringLength(255)]
        public string? AnhDaiDien { get; set; }

        public int VaiTro { get; set; } = Models.VaiTro.KhachHang;

        public bool HoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public GioHang? GioHang { get; set; }

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

        public ICollection<ThuCung> ThuCungs { get; set; } = new List<ThuCung>();

        public ICollection<LichHen> LichHenKhachHangs { get; set; } = new List<LichHen>();

        public ICollection<LichHen> LichHenPhuTrachs { get; set; } = new List<LichHen>();

        public ICollection<PhieuNhap> PhieuNhapNhanViens { get; set; } = new List<PhieuNhap>();

        public ICollection<HoaDonDichVu> HoaDonDichVuNhanViens { get; set; } = new List<HoaDonDichVu>();
    }
}
