using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class ThuCungFormViewModel
    {
        public int ThuCungId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thú cưng.")]
        [StringLength(100, ErrorMessage = "Tên thú cưng không được vượt quá 100 ký tự.")]
        [Display(Name = "Tên thú cưng")]
        public string TenThuCung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loài.")]
        [StringLength(50, ErrorMessage = "Tên loài không được vượt quá 50 ký tự.")]
        [Display(Name = "Loài")]
        public string Loai { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Tên giống không được vượt quá 100 ký tự.")]
        [Display(Name = "Giống")]
        public string? Giong { get; set; }

        [StringLength(20, ErrorMessage = "Giới tính không được vượt quá 20 ký tự.")]
        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [Range(0, 200, ErrorMessage = "Cân nặng không hợp lệ.")]
        [Display(Name = "Cân nặng (kg)")]
        public decimal? CanNang { get; set; }

        [StringLength(100, ErrorMessage = "Màu lông không được vượt quá 100 ký tự.")]
        [Display(Name = "Màu lông")]
        public string? MauLong { get; set; }

        [StringLength(1000, ErrorMessage = "Ghi chú không được vượt quá 1000 ký tự.")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Display(Name = "Ảnh thú cưng")]
        public IFormFile? TepAnh { get; set; }

        public string? HinhAnhHienTai { get; set; }
    }
}
