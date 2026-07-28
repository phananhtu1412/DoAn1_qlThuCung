using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.Models
{
    public class NhaCungCap
    {
        [Key]
        public int NhaCungCapId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã nhà cung cấp.")]
        [StringLength(30, ErrorMessage = "Mã nhà cung cấp không được vượt quá 30 ký tự.")]
        public string MaNhaCungCap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp.")]
        [StringLength(150, ErrorMessage = "Tên nhà cung cấp không được vượt quá 150 ký tự.")]
        public string TenNhaCungCap { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự.")]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [StringLength(150, ErrorMessage = "Email không được vượt quá 150 ký tự.")]
        public string? Email { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không được vượt quá 255 ký tự.")]
        public string? DiaChi { get; set; }

        public bool HoatDong { get; set; } = true;

        public ICollection<PhieuNhap> PhieuNhaps { get; set; } = new List<PhieuNhap>();
    }
}
