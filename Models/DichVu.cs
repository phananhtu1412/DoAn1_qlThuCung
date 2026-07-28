using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class DichVu
    {
        [Key]
        public int DichVuId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã dịch vụ.")]
        [StringLength(30, ErrorMessage = "Mã dịch vụ không được vượt quá 30 ký tự.")]
        public string MaDichVu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ.")]
        [StringLength(150, ErrorMessage = "Tên dịch vụ không được vượt quá 150 ký tự.")]
        public string TenDichVu { get; set; } = string.Empty;

        [StringLength(800, ErrorMessage = "Mô tả không được vượt quá 800 ký tự.")]
        public string? MoTa { get; set; }

        public string? QuyTrinh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaDuoi5Kg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTu5Den10Kg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTren10Kg { get; set; }

        public int ThoiLuongPhut { get; set; }

        [StringLength(255, ErrorMessage = "Đường dẫn ảnh không được vượt quá 255 ký tự.")]
        public string? HinhAnh { get; set; }

        public bool HoatDong { get; set; } = true;

        public ICollection<ChiTietLichHen> ChiTietLichHens { get; set; } = new List<ChiTietLichHen>();

        public ICollection<ChiTietHoaDonDichVu> ChiTietHoaDonDichVus { get; set; } = new List<ChiTietHoaDonDichVu>();
    }
}
