using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.Models
{
    public class LichHen
    {
        [Key]
        public int LichHenId { get; set; }

        [Required]
        [StringLength(20)]
        public string MaLichHen { get; set; } = string.Empty;

        public int TaiKhoanId { get; set; }

        public TaiKhoan? KhachHang { get; set; }

        public int ThuCungId { get; set; }

        public ThuCung? ThuCung { get; set; }

        public int? NhanVienPhuTrachId { get; set; }

        public TaiKhoan? NhanVienPhuTrach { get; set; }

        public DateTime ThoiGianHen { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [StringLength(1000)]
        public string? KetQuaChamSoc { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } = TrangThaiLichHen.ChoXacNhan;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<ChiTietLichHen> ChiTietLichHens { get; set; } = new List<ChiTietLichHen>();

        public HoaDonDichVu? HoaDonDichVu { get; set; }
    }
}
