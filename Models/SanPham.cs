using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn1_QLThuCung.Models
{
    public class SanPham
    {
        [Key]
        public int SanPhamId { get; set; }


        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm.")]
        [StringLength(30)]
        public string MaSanPham { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(200)]
        public string TenSanPham { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MoTa { get; set; }

        public string? MoTaChiTiet { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn hoặc bằng 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? GiaCu { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không hợp lệ.")]
        public int SoLuongTon { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu không hợp lệ.")]
        public int TonToiThieu { get; set; } = 5;

        [StringLength(2000)]
        public string? HinhAnh { get; set; }

        [NotMapped]

        public List<string> DanhSachHinhAnh
        {
            get
            {
                if (string.IsNullOrWhiteSpace(HinhAnh))
                {
                    return new List<string> { "/images/product-default.svg" };
                }

                return HinhAnh
                    .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct()
                    .ToList();
            }
        }

        [NotMapped]
        public string AnhDaiDien => DanhSachHinhAnh.First();

        public bool NoiBat { get; set; }

        public bool DangKinhDoanh { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public int DanhMucId { get; set; }

        public DanhMuc? DanhMuc { get; set; }

        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}
