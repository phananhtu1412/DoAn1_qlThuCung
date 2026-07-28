using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.ViewModels
{
    public class HoaDonDichVuViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn lịch hẹn.")]
        public int LichHenId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        public string PhuongThucThanhToan { get; set; } = Models.PhuongThucThanhToan.TienMat;

        [Range(0, double.MaxValue, ErrorMessage = "Giảm giá không hợp lệ.")]
        public decimal GiamGia { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số tiền khách trả không hợp lệ.")]
        public decimal SoTienKhachTra { get; set; }
    }
}
