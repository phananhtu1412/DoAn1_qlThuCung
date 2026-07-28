using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class HoaDonDichVu
    {
        [Key]
        public int HoaDonDichVuId { get; set; }

        [Required]
        [StringLength(30)]
        public string MaHoaDon { get; set; } = string.Empty;

        public int LichHenId { get; set; }

        public LichHen? LichHen { get; set; }

        public int NhanVienId { get; set; }

        public TaiKhoan? NhanVien { get; set; }

        [Required]
        [StringLength(50)]
        public string PhuongThucThanhToan { get; set; } = Models.PhuongThucThanhToan.TienMat;

        [StringLength(50)]
        public string TrangThai { get; set; } = "Chưa thanh toán";

        [Column(TypeName = "decimal(18,2)")]
        public decimal TamTinh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiamGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoTienKhachTra { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienThua { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<ChiTietHoaDonDichVu> ChiTietHoaDonDichVus { get; set; } = new List<ChiTietHoaDonDichVu>();
    }
}
