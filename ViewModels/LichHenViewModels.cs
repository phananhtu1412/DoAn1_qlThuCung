using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class DatLichViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn thú cưng.")]
        [Display(Name = "Thú cưng")]
        public int ThuCungId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ít nhất một dịch vụ.")]
        [Display(Name = "Dịch vụ chăm sóc")]
        public List<int> DichVuIds { get; set; } = new();

        [Required(ErrorMessage = "Vui lòng chọn ngày giờ hẹn.")]
        [Display(Name = "Ngày giờ hẹn")]
        public DateTime ThoiGianHen { get; set; } = DateTime.Now.AddDays(1);

        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
        [Display(Name = "Ghi chú chăm sóc")]
        public string? GhiChu { get; set; }
    }
}
