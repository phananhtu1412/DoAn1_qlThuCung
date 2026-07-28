using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class ChiTietHoaDonDichVu
    {
        [Key]
        public int ChiTietHoaDonDichVuId { get; set; }

        public int HoaDonDichVuId { get; set; }

        public HoaDonDichVu? HoaDonDichVu { get; set; }

        public int DichVuId { get; set; }

        public DichVu? DichVu { get; set; }

        public int SoLuong { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiamGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }
    }
}
