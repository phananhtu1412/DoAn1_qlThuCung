using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class PhieuNhap
    {
        [Key]
        public int PhieuNhapId { get; set; }

        [Required]
        [StringLength(30)]
        public string MaPhieuNhap { get; set; } = string.Empty;

        public int NhaCungCapId { get; set; }

        public NhaCungCap? NhaCungCap { get; set; }

        public int NhanVienId { get; set; }

        public TaiKhoan? NhanVien { get; set; }

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string TrangThai { get; set; } = "Đã nhập kho";

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}
