using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.Models
{
    public class GioHang
    {
        [Key]
        public int GioHangId { get; set; }

        public int TaiKhoanId { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();
    }
}
