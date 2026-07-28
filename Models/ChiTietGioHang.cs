using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class ChiTietGioHang
    {
        [Key]
        public int ChiTietGioHangId { get; set; }

        public int GioHangId { get; set; }

        public GioHang? GioHang { get; set; }

        public int SanPhamId { get; set; }

        public SanPham? SanPham { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        public int SoLuong { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [NotMapped]
        public decimal ThanhTien => DonGia * SoLuong;
    }
}
