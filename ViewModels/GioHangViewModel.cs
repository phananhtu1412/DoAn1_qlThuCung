using DoAn1_QLThuCung.Models;

namespace DoAn1_QLThuCung.ViewModels
{
    public class GioHangViewModel
    {
        public List<ChiTietGioHang> ChiTietGioHangs { get; set; } = new();

        public int TongSoLuong => ChiTietGioHangs.Sum(x => x.SoLuong);

        public decimal TamTinh => ChiTietGioHangs.Sum(x => x.DonGia * x.SoLuong);
    }
}
