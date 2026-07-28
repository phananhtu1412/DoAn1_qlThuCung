using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class ChiTietPhieuNhap
    {
        [Key]
        public int ChiTietPhieuNhapId { get; set; }

        public int PhieuNhapId { get; set; }

        public PhieuNhap? PhieuNhap { get; set; }

        public int SanPhamId { get; set; }

        public SanPham? SanPham { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGiaNhap { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }
    }
}
