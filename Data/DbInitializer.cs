using DoAn1_QLThuCung.Models;

namespace DoAn1_QLThuCung.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            TaoTaiKhoanMau(context);
            TaoDanhMucMau(context);
            TaoSanPhamMau(context);
            TaoDichVuChamSocMau(context);
            TaoNhaCungCapMau(context);
            TaoThuCungMau(context);
        }


        private static void TaoTaiKhoanMau(ApplicationDbContext context)
        {
            ThemTaiKhoanNeuChuaCo(
                context,
                "admin",
                "Quản trị viên",
                "admin@cutepets.local",
                "0987654321",
                "Admin123",
                "Hà Nội",
                VaiTro.QuanTriVien
            );

            ThemTaiKhoanNeuChuaCo(
                context,
                "staff",
                "Nhân viên cửa hàng",
                "staff@cutepets.local",
                "0977777777",
                "Staff123",
                "Hà Nội",
                VaiTro.NhanVien
            );

            ThemTaiKhoanNeuChuaCo(
                context,
                "customer",
                "Khách hàng",
                "customer@cutepets.local",
                "0955555555",
                "Customer123",
                "Cầu Giấy, Hà Nội",
                VaiTro.KhachHang
            );

            context.SaveChanges();

            foreach (var taiKhoan in context.TaiKhoans)
            {
                if (!context.GioHangs.Any(x => x.TaiKhoanId == taiKhoan.TaiKhoanId))
                {
                    context.GioHangs.Add(new GioHang
                    {
                        TaiKhoanId = taiKhoan.TaiKhoanId
                    });
                }
            }

            context.SaveChanges();
        }

        private static void ThemTaiKhoanNeuChuaCo(
            ApplicationDbContext context,
            string tenDangNhap,
            string hoTen,
            string email,
            string soDienThoai,
            string matKhau,
            string diaChi,
            int vaiTro
        )
        {
            if (context.TaiKhoans.Any(x => x.TenDangNhap == tenDangNhap))
            {
                return;
            }

            context.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                HoTen = hoTen,
                Email = email,
                SoDienThoai = soDienThoai,
                MatKhau = matKhau,
                DiaChi = diaChi,
                VaiTro = vaiTro,
                HoatDong = true
            });
        }

        private static void TaoDanhMucMau(ApplicationDbContext context)
        {
            if (context.DanhMucs.Any())
            {
                return;
            }

            context.DanhMucs.AddRange(
                new DanhMuc
                {
                    TenDanhMuc = "Sản phẩm cho chó",
                    MoTa = "Thức ăn, đồ dùng và phụ kiện cho chó."
                },
                new DanhMuc
                {
                    TenDanhMuc = "Sản phẩm cho mèo",
                    MoTa = "Thức ăn, cát vệ sinh và phụ kiện cho mèo."
                },
                new DanhMuc
                {
                    TenDanhMuc = "Phụ kiện thú cưng",
                    MoTa = "Dây dắt, đồ chơi, bát ăn và phụ kiện chăm sóc."
                }
            );

            context.SaveChanges();
        }

        private static void TaoSanPhamMau(ApplicationDbContext context)
        {
            if (context.SanPhams.Any())
            {
                return;
            }

            int danhMucCho = context.DanhMucs
                .First(x => x.TenDanhMuc == "Sản phẩm cho chó")
                .DanhMucId;

            int danhMucMeo = context.DanhMucs
                .First(x => x.TenDanhMuc == "Sản phẩm cho mèo")
                .DanhMucId;

            int danhMucPhuKien = context.DanhMucs
                .First(x => x.TenDanhMuc == "Phụ kiện thú cưng")
                .DanhMucId;

            context.SanPhams.AddRange(
                new SanPham
                {
                    MaSanPham = "SPCHO001",
                    TenSanPham = "Thức ăn dinh dưỡng cho chó",
                    MoTa = "Hạt dinh dưỡng cân bằng dành cho chó trưởng thành.",
                    MoTaChiTiet = "Giàu protein, vitamin và khoáng chất, hỗ trợ tiêu hóa và bộ lông khỏe mạnh.",
                    Gia = 125000,
                    GiaCu = 145000,
                    SoLuongTon = 60,
                    TonToiThieu = 10,
                    DanhMucId = danhMucCho,
                    NoiBat = true,
                    HinhAnh = "/images/product-dog.svg|/images/product-detail.svg"
                },
                new SanPham
                {
                    MaSanPham = "SPCHO002",
                    TenSanPham = "Đồ chơi bóng mềm cho chó",
                    MoTa = "Bóng mềm an toàn, phù hợp vui chơi trong nhà.",
                    Gia = 69000,
                    SoLuongTon = 35,
                    TonToiThieu = 8,
                    DanhMucId = danhMucCho,
                    NoiBat = true,
                    HinhAnh = "/images/product-ball.svg"
                },
                new SanPham
                {
                    MaSanPham = "SPMEO001",
                    TenSanPham = "Thức ăn hạt cho mèo",
                    MoTa = "Hạt cho mèo vị cá hồi, hỗ trợ tiêu hóa.",
                    Gia = 118000,
                    SoLuongTon = 55,
                    TonToiThieu = 10,
                    DanhMucId = danhMucMeo,
                    NoiBat = true,
                    HinhAnh = "/images/product-cat.svg|/images/product-detail.svg"
                },
                new SanPham
                {
                    MaSanPham = "SPMEO002",
                    TenSanPham = "Cát vệ sinh khử mùi",
                    MoTa = "Cát vón nhanh, kiểm soát mùi hiệu quả.",
                    Gia = 89000,
                    SoLuongTon = 70,
                    TonToiThieu = 12,
                    DanhMucId = danhMucMeo,
                    NoiBat = true,
                    HinhAnh = "/images/product-litter.svg"
                },
                new SanPham
                {
                    MaSanPham = "SPPK001",
                    TenSanPham = "Dây dắt phản quang",
                    MoTa = "Dây dắt chắc chắn, phản quang khi đi tối.",
                    Gia = 85000,
                    SoLuongTon = 30,
                    TonToiThieu = 6,
                    DanhMucId = danhMucPhuKien,
                    HinhAnh = "/images/product-leash.svg"
                },
                new SanPham
                {
                    MaSanPham = "SPPK002",
                    TenSanPham = "Bát ăn chống trượt",
                    MoTa = "Bát ăn có đế cao su chống trượt.",
                    Gia = 76000,
                    SoLuongTon = 28,
                    TonToiThieu = 6,
                    DanhMucId = danhMucPhuKien,
                    HinhAnh = "/images/product-bowl.svg"
                }
            );

            context.SaveChanges();
        }

        private static void TaoDichVuChamSocMau(ApplicationDbContext context)
        {
            ThemDichVuNeuChuaCo(
                context,
                "DV001",
                "Tắm sấy thú cưng",
                "Làm sạch cơ thể, vệ sinh tai, móng và sấy khô an toàn.",
                "Kiểm tra tình trạng lông; tắm; vệ sinh tai và móng; sấy khô; chải lông.",
                120000,
                160000,
                220000,
                60,
                "/images/service-bath.svg"
            );

            ThemDichVuNeuChuaCo(
                context,
                "DV002",
                "Cắt tỉa lông",
                "Cắt tỉa gọn gàng và tạo kiểu phù hợp với từng giống thú cưng.",
                "Tư vấn kiểu; vệ sinh; cắt tỉa; hoàn thiện.",
                180000,
                230000,
                300000,
                90,
                "/images/service-groom.svg"
            );

            ThemDichVuNeuChuaCo(
                context,
                "DV003",
                "Vệ sinh tai và cắt móng",
                "Làm sạch tai và cắt móng đúng kỹ thuật.",
                "Kiểm tra; vệ sinh tai; cắt móng; làm sạch sau dịch vụ.",
                70000,
                90000,
                120000,
                30,
                "/images/service-bath.svg"
            );

            ThemDichVuNeuChuaCo(
                context,
                "DV004",
                "Spa chăm sóc lông",
                "Ủ dưỡng, gỡ rối và chăm sóc giúp lông mềm mượt.",
                "Chải lông; gỡ rối; ủ dưỡng; sấy; hoàn thiện.",
                180000,
                240000,
                320000,
                75,
                "/images/service-groom.svg"
            );

            ThemDichVuNeuChuaCo(
                context,
                "DV005",
                "Combo chăm sóc toàn diện",
                "Tắm sấy, vệ sinh tai, cắt móng và cắt tỉa cơ bản.",
                "Tiếp nhận; tắm sấy; vệ sinh; cắt tỉa; bàn giao.",
                280000,
                360000,
                480000,
                120,
                "/images/service-groom.svg"
            );

            context.SaveChanges();
        }

        private static void ThemDichVuNeuChuaCo(
            ApplicationDbContext context,
            string ma,
            string ten,
            string moTa,
            string quyTrinh,
            decimal giaNho,
            decimal giaVua,
            decimal giaLon,
            int thoiLuong,
            string hinhAnh
        )
        {
            if (context.DichVus.Any(x => x.MaDichVu == ma))
            {
                return;
            }

            context.DichVus.Add(new DichVu
            {
                MaDichVu = ma,
                TenDichVu = ten,
                MoTa = moTa,
                QuyTrinh = quyTrinh,
                GiaDuoi5Kg = giaNho,
                GiaTu5Den10Kg = giaVua,
                GiaTren10Kg = giaLon,
                ThoiLuongPhut = thoiLuong,
                HinhAnh = hinhAnh,
                HoatDong = true
            });
        }

        private static void TaoNhaCungCapMau(ApplicationDbContext context)
        {
            if (context.NhaCungCaps.Any())
            {
                return;
            }

            context.NhaCungCaps.AddRange(
                new NhaCungCap
                {
                    MaNhaCungCap = "NCC001",
                    TenNhaCungCap = "PetFood Việt Nam",
                    SoDienThoai = "0901000001",
                    Email = "petfood@example.com",
                    DiaChi = "Hà Nội"
                },
                new NhaCungCap
                {
                    MaNhaCungCap = "NCC002",
                    TenNhaCungCap = "An Phát Pet",
                    SoDienThoai = "0901000002",
                    Email = "anphat@example.com",
                    DiaChi = "Bắc Giang"
                }
            );

            context.SaveChanges();
        }

        private static void TaoThuCungMau(ApplicationDbContext context)
        {
            if (context.ThuCungs.Any())
            {
                return;
            }

            var khachHang = context.TaiKhoans
                .First(x => x.VaiTro == VaiTro.KhachHang);

            context.ThuCungs.AddRange(
                new ThuCung
                {
                    TenThuCung = "Bánh Bao",
                    Loai = "Chó",
                    Giong = "Poodle",
                    GioiTinh = "Đực",
                    NgaySinh = DateTime.Today.AddYears(-2),
                    CanNang = 2.8m,
                    MauLong = "Nâu",
                    GhiChu = "Hiền, quen máy sấy mức nhẹ.",
                    TaiKhoanId = khachHang.TaiKhoanId,
                    HinhAnh = "/images/pet-dog.svg"
                },
                new ThuCung
                {
                    TenThuCung = "Mèo Mập",
                    Loai = "Mèo",
                    Giong = "Mèo Anh lông ngắn",
                    GioiTinh = "Cái",
                    NgaySinh = DateTime.Today.AddYears(-1),
                    CanNang = 4.2m,
                    MauLong = "Xám trắng",
                    GhiChu = "Không thích tiếng ồn lớn.",
                    TaiKhoanId = khachHang.TaiKhoanId,
                    HinhAnh = "/images/pet-cat.svg"
                }
            );

            context.SaveChanges();
        }
    }
}
