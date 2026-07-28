using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class DonHang
    {
        [Key]
        public int DonHangId { get; set; }

        [Required]
        [StringLength(20)]
        public string MaDonHang { get; set; } = string.Empty;

        public int TaiKhoanId { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TinhThanh { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string QuanHuyen { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string PhuongXa { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string DiaChiChiTiet { get; set; } = string.Empty;

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [Required]
        [StringLength(50)]
        public string PhuongThucThanhToan { get; set; } = Models.PhuongThucThanhToan.KhiNhanHang;

        [Required]
        [StringLength(50)]
        public string TrangThaiThanhToan { get; set; } = Models.TrangThaiThanhToan.ChuaThanhToan;

        [Required]
        [StringLength(50)]
        public string TrangThaiDonHang { get; set; } = Models.TrangThaiDon.ChoXacNhan;

        [StringLength(100)]
        public string? MaGiaoDich { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TamTinh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiamGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        public DateTime? NgayHoanThanh { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
    }
}
