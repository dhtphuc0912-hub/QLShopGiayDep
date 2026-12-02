CREATE DATABASE QuanLyShopGiay;
GO

USE QuanLyShopGiay;
GO

-- =============================================
-- 1. CÁC BẢNG DANH MỤC GỐC (Không có Khóa ngoại)
-- =============================================

CREATE TABLE NhanVien (
    MaNV VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(255),
    SDT VARCHAR(15),
    LuongCB DECIMAL(18,0),
    TongGioLam FLOAT
);

CREATE TABLE KhachHang (
    MaKH VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) UNIQUE -- SDT nên Unique để tìm kiếm dễ dàng lúc bán hàng
);

CREATE TABLE KhuyenMai (
    MaKM VARCHAR(20) PRIMARY KEY,
    TenKM NVARCHAR(100) NOT NULL,
    PhanTramGiam FLOAT,
    NgayBatDau DATETIME,
    NgayKetThuc DATETIME,
    DonHangToiThieu DECIMAL(18,0)
);

CREATE TABLE Loai (
    MaLoai VARCHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE ThuongHieu (
    MaTH VARCHAR(20) PRIMARY KEY,
    TenTH NVARCHAR(100) NOT NULL
);

CREATE TABLE KichThuoc (
    MaSize VARCHAR(20) PRIMARY KEY,
    TenSize NVARCHAR(50) NOT NULL
);

CREATE TABLE Mau (
    MaMau VARCHAR(20) PRIMARY KEY,
    TenMau NVARCHAR(50) NOT NULL
);

-- =============================================
-- 2. CÁC BẢNG PHỤ THUỘC (Chứa Khóa ngoại)
-- =============================================

-- Quan hệ 1-1 với bảng NhanVien
CREATE TABLE TaiKhoan (
    MaNV VARCHAR(20) PRIMARY KEY, 
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    Quyen NVARCHAR(50),
    GioVaoLam DATETIME,
    GioKetThuc DATETIME,
    TrangThai BIT,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE SanPham (
    MaSP VARCHAR(20) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    HinhAnh VARCHAR(255),
    MaTH VARCHAR(20),
    MaLoai VARCHAR(20),
    TrangThai INT, -- Giữ nguyên kiểu INT theo sơ đồ
    CONSTRAINT FK_SanPham_ThuongHieu FOREIGN KEY (MaTH) REFERENCES ThuongHieu(MaTH),
    CONSTRAINT FK_SanPham_DanhLoai FOREIGN KEY (MaLoai) REFERENCES Loai(MaLoai)
);

CREATE TABLE CTSanPham (
    MaCTSP INT IDENTITY(1,1) PRIMARY KEY, -- Đặt IDENTITY(1,1) để tự sinh mã biến thể
    MaSP VARCHAR(20),
    MaSize VARCHAR(20),
    MaMau VARCHAR(20),
    SoLuong INT DEFAULT 0,
    GiaBan DECIMAL(18,0),
    CONSTRAINT FK_CTSanPham_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),
    CONSTRAINT FK_CTSanPham_Size FOREIGN KEY (MaSize) REFERENCES KichThuoc(MaSize),
    CONSTRAINT FK_CTSanPham_Mau FOREIGN KEY (MaMau) REFERENCES Mau(MaMau),
    CONSTRAINT UNQ_BienThe_SanPham UNIQUE (MaSP, MaSize, MaMau) -- Chống tạo trùng 1 đôi giày có cùng màu/size
);

CREATE TABLE HoaDon (
    MaHD VARCHAR(20) PRIMARY KEY,
    NgayBan DATETIME DEFAULT GETDATE(),
    MaNV VARCHAR(20),
    MaKH VARCHAR(20),
    MaKM VARCHAR(20) NULL, -- Cho phép NULL nếu khách mua không dùng mã giảm giá
    ThanhTien DECIMAL(18,0),
    TienGiam DECIMAL(18,0),
    HinhThucThanhToan NVARCHAR(50),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_HoaDon_KhuyenMai FOREIGN KEY (MaKM) REFERENCES KhuyenMai(MaKM)
);

CREATE TABLE CTHoaDon (
    MaHD VARCHAR(20),
    MaCTSP INT,
    SoLuong INT,
    DonGia DECIMAL(18,0),
    TongTien DECIMAL(18,0),
    PRIMARY KEY (MaHD, MaCTSP), -- Khóa chính kép (Composite Key)
    CONSTRAINT FK_CTHoaDon_HoaDon FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    CONSTRAINT FK_CTHoaDon_CTSanPham FOREIGN KEY (MaCTSP) REFERENCES CTSanPham(MaCTSP)
);
GO

-- 1. ĐỔ DỮ LIỆU NHÂN VIÊN & TÀI KHOẢN (1 Quản lý, 5 Nhân viên)
INSERT INTO NhanVien (MaNV, HoTen, DiaChi, SDT, LuongCB, TongGioLam) VALUES
('QL01', N'Bùi Mạnh Huy', N'TP.HCM', '0901111111', 15000000, 0),
('NV01', N'Phạm Thanh Quỳnh', N'TP.HCM', '0902222222', 7000000, 0),
('NV02', N'Dương Hoàng Thiên Phúc', N'TP.HCM', '0903333333', 7000000, 0),
('NV03', N'Phạm Minh Nhật', N'TP.HCM', '0904444444', 7000000, 0),
('NV04', N'Phạm Thị Mai', N'TP.HCM', '0905555555', 7000000, 0),
('NV05', N'Vũ Đức Cường', N'TP.HCM', '0906666666', 7000000, 0);

INSERT INTO TaiKhoan (MaNV, TenDangNhap, MatKhau, Quyen, GioVaoLam, GioKetThuc, TrangThai) VALUES
('QL01', 'admin', '123456', N'Quản lý', NULL, NULL, 1),
('NV01', 'quynhpt', '123456', N'Nhân viên', NULL, NULL, 1),
('NV02', 'phucdht', '123456', N'Nhân viên', NULL, NULL, 1),
('NV03', 'nhatpm', '123456', N'Nhân viên', NULL, NULL, 1),
('NV04', 'maipt', '123456', N'Nhân viên', NULL, NULL, 1),
('NV05', 'cuongvd', '123456', N'Nhân viên', NULL, NULL, 1);

-- 2. ĐỔ DỮ LIỆU KHÁCH HÀNG & KHUYẾN MÃI (Để test Form Bán Hàng)
INSERT INTO KhachHang (MaKH, HoTen, SDT) VALUES
('KH000', N'Khách vãng lai', '0000000000'),
('KH001', N'Nguyễn Văn A', '0988111222'),
('KH002', N'Trần Thị B', '0977333444');

INSERT INTO KhuyenMai (MaKM, TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, DonHangToiThieu) VALUES
('KM01', N'Giảm giá khai trương', 10, '2026-04-01', '2030-12-31', 1000000),
('KM02', N'Tri ân khách hàng', 20, '2026-04-01', '2030-12-31', 3000000);

-- 3. ĐỔ DỮ LIỆU CÁC DANH MỤC THUỘC TÍNH SẢN PHẨM
INSERT INTO Loai VALUES 
('L01', N'Sneaker'), ('L02', N'Chạy bộ'), ('L03', N'Bóng rổ'), ('L04', N'Slip-on');

INSERT INTO ThuongHieu VALUES 
('TH01', 'Nike'), ('TH02', 'Adidas'), ('TH03', 'Vans'), ('TH04', 'Converse'), ('TH05', 'Puma');

INSERT INTO KichThuoc VALUES 
('S40', '40'), ('S41', '41'), ('S42', '42');

INSERT INTO Mau VALUES 
('M01', N'Trắng'), ('M02', N'Đen'), ('M03', N'Đỏ'), ('M04', N'Xanh Dương'), ('M05', N'Xám');

-- 4. ĐỔ 20 SẢN PHẨM GỐC (Vỏ sản phẩm)
INSERT INTO SanPham (MaSP, TenSP, MoTa, HinhAnh, MaTH, MaLoai, TrangThai) VALUES
('SP01', 'Nike Air Force 1 07', N'Huyền thoại sneaker trắng', 'nike_af1_trang.jpg', 'TH01', 'L01', 1),
('SP02', 'Adidas Ultraboost 22', N'Giày chạy bộ cực êm', 'adidas_ub22_den.jpg', 'TH02', 'L02', 1),
('SP03', 'Vans Old Skool', N'Dòng giày trượt ván kinh điển', 'vans_oldskool_den.jpg', 'TH03', 'L01', 1),
('SP04', 'Converse Chuck Taylor', N'Cổ cao high-top', 'converse_chuck_den.jpg', 'TH04', 'L01', 1),
('SP05', 'Nike Air Max 90', N'Thiết kế đế Air nổi bật', 'nike_am90_do.jpg', 'TH01', 'L01', 1),
('SP06', 'Puma Suede Classic', N'Da lộn phong cách đường phố', 'puma_suede_xanh.jpg', 'TH05', 'L01', 1),
('SP07', 'Adidas Stan Smith', N'Trắng viền xanh thanh lịch', 'adidas_stan_trang.jpg', 'TH02', 'L01', 1),
('SP08', 'Nike Air Jordan 1 High', N'Giày bóng rổ huyền thoại', 'nike_aj1_do.jpg', 'TH01', 'L03', 1),
('SP09', 'Adidas NMD_R1', N'Sneaker dạo phố siêu nhẹ', 'adidas_nmd_xam.jpg', 'TH02', 'L01', 1),
('SP10', 'Converse Run Star Hike', N'Đế bánh mì cá tính', 'converse_hike_den.jpg', 'TH04', 'L01', 1),
('SP11', 'Vans Slip-On Classic', N'Giày lười caro Checkerboard', 'vans_slipon_trang.jpg', 'TH03', 'L04', 1),
('SP12', 'Nike Pegasus 39', N'Trợ thủ cho các runner', 'nike_pegasus_den.jpg', 'TH01', 'L02', 1),
('SP13', 'Adidas Superstar', N'Mũi vỏ sò trứ danh', 'adidas_superstar_trang.jpg', 'TH02', 'L01', 1),
('SP14', 'Puma RS-X', N'Form chunky năng động', 'puma_rsx_xam.jpg', 'TH05', 'L01', 1),
('SP15', 'Nike Blazer Mid 77', N'Cổ cao phong cách vintage', 'nike_blazer_trang.jpg', 'TH01', 'L01', 1),
('SP16', 'Adidas Yeezy Boost 350', N'Thiết kế độc đáo', 'adidas_yeezy_den.jpg', 'TH02', 'L01', 1),
('SP17', 'Converse Chuck 70', N'Bản nâng cấp êm ái hơn', 'converse_chuck70_xam.jpg', 'TH04', 'L01', 1),
('SP18', 'Vans Sk8-Hi', N'Cổ cao đậm chất skate', 'vans_sk8_den.jpg', 'TH03', 'L01', 1),
('SP19', 'Nike ZoomX Vaporfly', N'Đế carbon đua marathon', 'nike_vaporfly_do.jpg', 'TH01', 'L02', 1),
('SP20', 'Adidas Forum Low', N'Sneaker bóng rổ hoài cổ', 'adidas_forum_trang.jpg', 'TH02', 'L03', 1);

-- 5. ĐỔ CHI TIẾT SẢN PHẨM (Tự sinh MaCTSP, mỗi giày 3 size 40,41,42)
-- Giày màu Trắng (M01): SP01, SP07, SP11, SP13, SP15, SP20
INSERT INTO CTSanPham (MaSP, MaSize, MaMau, SoLuong, GiaBan)
SELECT MaSP, KichThuoc.MaSize, 'M01', 10, 2500000 
FROM SanPham CROSS JOIN KichThuoc WHERE MaSP IN ('SP01', 'SP07', 'SP11', 'SP13', 'SP15', 'SP20');

-- Giày màu Đen (M02): SP02, SP03, SP04, SP10, SP12, SP16, SP18
INSERT INTO CTSanPham (MaSP, MaSize, MaMau, SoLuong, GiaBan)
SELECT MaSP, KichThuoc.MaSize, 'M02', 15, 1800000 
FROM SanPham CROSS JOIN KichThuoc WHERE MaSP IN ('SP02', 'SP03', 'SP04', 'SP10', 'SP12', 'SP16', 'SP18');

-- Giày màu Đỏ (M03): SP05, SP08, SP19
INSERT INTO CTSanPham (MaSP, MaSize, MaMau, SoLuong, GiaBan)
SELECT MaSP, KichThuoc.MaSize, 'M03', 8, 3500000 
FROM SanPham CROSS JOIN KichThuoc WHERE MaSP IN ('SP05', 'SP08', 'SP19');

-- Giày màu Xanh Dương (M04): SP06
INSERT INTO CTSanPham (MaSP, MaSize, MaMau, SoLuong, GiaBan)
SELECT MaSP, KichThuoc.MaSize, 'M04', 12, 1600000 
FROM SanPham CROSS JOIN KichThuoc WHERE MaSP IN ('SP06');

-- Giày màu Xám (M05): SP09, SP14, SP17
INSERT INTO CTSanPham (MaSP, MaSize, MaMau, SoLuong, GiaBan)
SELECT MaSP, KichThuoc.MaSize, 'M05', 20, 2100000 
FROM SanPham CROSS JOIN KichThuoc WHERE MaSP IN ('SP09', 'SP14', 'SP17');
GO

ALTER TABLE Loai ADD TrangThai INT DEFAULT 1;
GO
ALTER TABLE ThuongHieu ADD TrangThai INT DEFAULT 1;
GO
UPDATE Loai SET TrangThai = 1;
UPDATE ThuongHieu SET TrangThai = 1;
GO