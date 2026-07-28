namespace DoAn1_QLThuCung.ViewModels
{
    public class BaoCaoViewModel
    {
        public DateTime TuNgay { get; set; }

        public DateTime DenNgay { get; set; }

        public decimal DoanhThuSanPham { get; set; }

        public decimal DoanhThuDichVu { get; set; }

        public decimal TongDoanhThu => DoanhThuSanPham + DoanhThuDichVu;

        public int SoDonHang { get; set; }

        public int SoLichDichVu { get; set; }

        public int SoKhachHangMoi { get; set; }

        public int SoSanPhamSapHet { get; set; }

        public List<XepHangViewModel> TopSanPhams { get; set; } = new();

        public List<XepHangViewModel> TopDichVus { get; set; } = new();

        public List<ThongKeDanhMucViewModel> ThongKeDanhMucs { get; set; } = new();
    }

    public class XepHangViewModel
    {
        public string Ten { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public decimal DoanhThu { get; set; }
    }

    public class ThongKeDanhMucViewModel
    {
        public string Ten { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public decimal DoanhThu { get; set; }
    }
}
