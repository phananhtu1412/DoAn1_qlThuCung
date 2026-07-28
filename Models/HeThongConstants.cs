namespace DoAn1_QLThuCung.Models
{
    public static class VaiTro
    {
        public const int KhachHang = 1;
        public const int NhanVien = 2;
        public const int QuanTriVien = 4;
    }

    public static class TrangThaiDon
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DaXacNhan = "Đã xác nhận";
        public const string DangGiaoHang = "Đang giao hàng";
        public const string DaHoanThanh = "Đã hoàn thành";
        public const string DaHuy = "Đã hủy";
    }

    public static class TrangThaiThanhToan
    {
        public const string ChuaThanhToan = "Chưa thanh toán";
        public const string ChoXacNhanChuyenKhoan = "Chờ xác nhận chuyển khoản";
        public const string DaThanhToan = "Đã thanh toán";
        public const string ThanhToanThatBai = "Thanh toán thất bại";
    }

    public static class PhuongThucThanhToan
    {
        public const string KhiNhanHang = "Thanh toán khi nhận hàng";
        public const string ChuyenKhoan = "Chuyển khoản ngân hàng";
        public const string TienMat = "Tiền mặt";
    }

    public static class TrangThaiLichHen
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DaXacNhan = "Đã xác nhận";
        public const string DangThucHien = "Đang thực hiện";
        public const string HoanThanh = "Hoàn thành";
        public const string DaHuy = "Đã hủy";
    }
}
