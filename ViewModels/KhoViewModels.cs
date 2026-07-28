using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class ChiTietNhapViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn sản phẩm.")]
        public int SanPhamId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        public int SoLuong { get; set; } = 1;

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá nhập không hợp lệ.")]
        public decimal DonGiaNhap { get; set; }
    }

    public class TaoPhieuNhapViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
        public int NhaCungCapId { get; set; }

        public string? GhiChu { get; set; }

        public List<ChiTietNhapViewModel> ChiTiets { get; set; } = new();
    }
}
