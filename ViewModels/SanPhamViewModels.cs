using DoAn1_QLThuCung.Models;
using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class SanPhamDanhSachViewModel
    {
        public List<SanPham> SanPhams { get; set; } = new();

        public List<DanhMuc> DanhMucs { get; set; } = new();

        public Dictionary<int, int> SoLuongDaBan { get; set; } = new();

        public string? TuKhoa { get; set; }

        public string? SapXep { get; set; }

        public int? DanhMucId { get; set; }

        public decimal? GiaTu { get; set; }

        public decimal? GiaDen { get; set; }
        public int TrangHienTai { get; set; } = 1;

        public int TongTrang { get; set; }

        public int TongSanPham { get; set; }

        public int SoSanPhamMoiTrang { get; set; } = 12;

        public bool CoTrangTruoc =>
            TrangHienTai > 1;

        public bool CoTrangSau =>
            TrangHienTai < TongTrang;
    }

    public class GoiYTimKiemViewModel
    {
        public int Id { get; set; }

        public string Ten { get; set; } = string.Empty;

        public string Loai { get; set; } = string.Empty;

        public string DuongDan { get; set; } = string.Empty;

        public string? HinhAnh { get; set; }
    }

    public class SanPhamFormViewModel
    {
        public int SanPhamId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm.")]
        [StringLength(30, ErrorMessage = "Mã sản phẩm không được vượt quá 30 ký tự.")]
        [Display(Name = "Mã sản phẩm")]
        public string MaSanPham { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm không được vượt quá 200 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả ngắn không được vượt quá 500 ký tự.")]
        [Display(Name = "Mô tả ngắn")]
        public string? MoTa { get; set; }

        [Display(Name = "Mô tả chi tiết")]
        public string? MoTaChiTiet { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá bán không hợp lệ.")]
        [Display(Name = "Giá bán")]
        public decimal Gia { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá cũ không hợp lệ.")]
        [Display(Name = "Giá cũ")]
        public decimal? GiaCu { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không hợp lệ.")]
        [Display(Name = "Số lượng tồn")]
        public int SoLuongTon { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu không hợp lệ.")]
        [Display(Name = "Tồn tối thiểu")]
        public int TonToiThieu { get; set; } = 5;

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [Display(Name = "Danh mục")]
        public int DanhMucId { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        public List<IFormFile> TepAnhs { get; set; } = new();

        public string? HinhAnhHienTai { get; set; }

        [Display(Name = "Sản phẩm nổi bật")]
        public bool NoiBat { get; set; }

        [Display(Name = "Đang kinh doanh")]
        public bool DangKinhDoanh { get; set; } = true;
    }
}
