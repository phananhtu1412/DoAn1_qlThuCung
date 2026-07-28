using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class ThuCung
    {
        [Key]
        public int ThuCungId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thú cưng.")]
        [StringLength(100)]
        public string TenThuCung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loài.")]
        [StringLength(50)]
        public string Loai { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Giong { get; set; }

        [StringLength(20)]
        public string? GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? CanNang { get; set; }

        [StringLength(100)]
        public string? MauLong { get; set; }

        [StringLength(1000)]
        public string? GhiChu { get; set; }

        [StringLength(255)]
        public string? HinhAnh { get; set; }

        public bool DangTheoDoi { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public int TaiKhoanId { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }

        public ICollection<LichHen> LichHens { get; set; } = new List<LichHen>();
    }
}
